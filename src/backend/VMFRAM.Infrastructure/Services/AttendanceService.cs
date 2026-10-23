using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;
using VMFRAM.IntegrationContracts.Contracts;

namespace VMFRAM.Infrastructure.Services;

public class AttendanceService : IAttendanceService
{
    private readonly VmframDbContext _db;
    private readonly IAuditService _audit;

    public AttendanceService(VmframDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<PagedResult<AttendanceSessionDto>> GetAttendanceSessionsAsync(
        DateTime? date = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? search = null,
        string? department = null,
        int page = 1,
        int pageSize = 15)
    {
        var query = _db.AttendanceSessions.AsNoTracking()
            .Include(s => s.Employee).ThenInclude(e => e!.Department)
            .Include(s => s.Shift)
            .AsQueryable();

        if (fromDate.HasValue && toDate.HasValue)
        {
            var f = fromDate.Value.Kind == DateTimeKind.Utc ? fromDate.Value.ToIst().Date : fromDate.Value.Date;
            var t = toDate.Value.Kind == DateTimeKind.Utc ? toDate.Value.ToIst().Date : toDate.Value.Date;
            query = query.Where(s => s.Date >= f && s.Date <= t);
        }
        else if (fromDate.HasValue)
        {
            var f = fromDate.Value.Kind == DateTimeKind.Utc ? fromDate.Value.ToIst().Date : fromDate.Value.Date;
            query = query.Where(s => s.Date >= f);
        }
        else if (toDate.HasValue)
        {
            var t = toDate.Value.Kind == DateTimeKind.Utc ? toDate.Value.ToIst().Date : toDate.Value.Date;
            query = query.Where(s => s.Date <= t);
        }
        else if (date.HasValue)
        {
            var targetDate = date.Value.Kind == DateTimeKind.Utc ? date.Value.ToIst().Date : date.Value.Date;
            query = query.Where(s => s.Date == targetDate);
        }
        else
        {
            var targetDate = IstClock.Today;
            query = query.Where(s => s.Date == targetDate);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s =>
                s.ArmyNumber.Contains(term) ||
                (s.Employee != null && (
                    s.Employee.Name.Contains(term) ||
                    s.Employee.Rank.Contains(term) ||
                    s.Employee.UnitBranch.Contains(term) ||
                    (s.Employee.Appointment != null && s.Employee.Appointment.Contains(term)) ||
                    (s.Employee.MobileNumber != null && s.Employee.MobileNumber.Contains(term)))));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(s => s.Employee != null && (s.Employee.UnitBranch.Contains(department) ||
                (s.Employee.Department != null && s.Employee.Department.UnitName.Contains(department))));
        }

        var total = await query.CountAsync();
        var sessions = await query
            .OrderBy(s => s.Employee != null ? s.Employee.SrNo : 0)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = sessions.Select(s => new AttendanceSessionDto
        {
            Id = s.Id,
            EmployeeId = s.EmployeeId,
            ArmyNumber = s.ArmyNumber,
            EmployeeName = s.Employee?.Name ?? string.Empty,
            Rank = s.Employee?.Rank ?? string.Empty,
            UnitBranch = s.Employee?.UnitBranch ?? string.Empty,
            Appointment = s.Employee?.Appointment ?? "—",
            Date = s.Date,
            ShiftName = s.Shift?.ShiftName,
            FirstInTime = s.FirstInTime,
            LastOutTime = s.LastOutTime,
            TotalHoursWorked = Math.Round(s.TotalHoursWorked, 2),
            Status = s.Status.ToString(),
            IsLate = s.IsLate,
            IsEarlyDeparture = s.IsEarlyDeparture,
            IsMissingOut = s.IsMissingOut,
            IsCorrected = s.IsCorrected,
            CorrectionReason = s.CorrectionReason
        }).ToList();

        return new PagedResult<AttendanceSessionDto>(dtos, total, page, pageSize);
    }

    public async Task<AttendanceEventDto> ProcessAttendanceEventAsync(AttendanceIngestionContract contract)
    {
        var armyNum = contract.ArmyNumber.Trim().ToUpper();
        var employee = await _db.Employees.Include(e => e.Shift).FirstOrDefaultAsync(e => e.ArmyNumber == armyNum);
        if (employee == null)
        {
            throw new InvalidOperationException($"Employee with Army Number {armyNum} not found.");
        }

        // Resolve Device and GateId if provided
        Device? dev = null;
        if (contract.DeviceId.HasValue)
        {
            dev = await _db.Devices.Include(d => d.Gate).AsNoTracking().FirstOrDefaultAsync(d => d.Id == contract.DeviceId.Value);
        }
        var targetGateId = contract.GateId ?? dev?.GateId;

        var eventTime = contract.EventTime;

        // Fetch employee's latest punch OVERALL (no day/night reset, no midnight boundary!)
        var lastPunch = await _db.AttendanceEvents
            .Where(ae => ae.EmployeeId == employee.Id)
            .OrderByDescending(ae => ae.EventTime)
            .FirstOrDefaultAsync();

        // Anti-passback / Deduplication rule: ignore accidental double-scans within 20 seconds
        if (lastPunch != null && Math.Abs((eventTime - lastPunch.EventTime).TotalSeconds) < 20)
        {
            return new AttendanceEventDto
            {
                Id = lastPunch.Id,
                EmployeeId = lastPunch.EmployeeId,
                ArmyNumber = lastPunch.ArmyNumber,
                EmployeeName = employee.Name,
                Rank = employee.Rank,
                Direction = lastPunch.Direction.ToString(),
                EventTime = lastPunch.EventTime,
                IsSimulated = lastPunch.IsSimulated
            };
        }

        // Pure State-based Toggle:
        // If last punch was IN -> this MUST be OUT (even if 5 days later!)
        // If last punch was OUT (or never punched) -> this MUST be IN!
        MovementDirection dir;
        if (string.Equals(contract.Direction, "OUT", StringComparison.OrdinalIgnoreCase))
        {
            dir = MovementDirection.OUT;
        }
        else if (string.Equals(contract.Direction, "IN", StringComparison.OrdinalIgnoreCase))
        {
            dir = MovementDirection.IN;
        }
        else
        {
            if (lastPunch == null || lastPunch.Direction == MovementDirection.OUT)
            {
                dir = MovementDirection.IN;
            }
            else
            {
                dir = MovementDirection.OUT;
            }
        }

        var rawEvent = new AttendanceEvent
        {
            EmployeeId = employee.Id,
            ArmyNumber = employee.ArmyNumber,
            GateId = targetGateId,
            DeviceId = contract.DeviceId,
            Direction = dir,
            EventTime = eventTime,
            ReceiptTime = IstClock.Now,
            SourceEventId = contract.SourceEventId,
            ConfidenceScore = contract.ConfidenceScore ?? 0.98,
            IsSimulated = contract.IsSimulated,
            IsProcessed = true
        };

        _db.AttendanceEvents.Add(rawEvent);

        // Update or create daily AttendanceSession in IST (clean presence log, no late/shift penalties)
        var sessionDate = eventTime.ToIst().Date;
        var session = await _db.AttendanceSessions.FirstOrDefaultAsync(s => s.EmployeeId == employee.Id && s.Date == sessionDate);

        if (session == null)
        {
            session = new AttendanceSession
            {
                EmployeeId = employee.Id,
                ArmyNumber = employee.ArmyNumber,
                Date = sessionDate,
                ShiftId = employee.ShiftId,
                Status = AttendanceStatus.Present
            };
            _db.AttendanceSessions.Add(session);
        }

        if (dir == MovementDirection.IN)
        {
            session.FirstInTime ??= eventTime;
            session.Status = AttendanceStatus.Present;
        }
        else // OUT
        {
            session.LastOutTime = eventTime;
            session.Status = AttendanceStatus.Present;
        }

        if (session.FirstInTime != null && session.LastOutTime != null)
        {
            var duration = session.LastOutTime.Value - session.FirstInTime.Value;
            session.TotalHoursWorked = Math.Max(0, duration.TotalHours);
            session.IsMissingOut = false;
        }

        await _db.SaveChangesAsync();

        string? gateName = dev?.Gate?.GateName;
        string? gateLocation = dev?.Gate?.Location ?? dev?.Location;
        string? deviceCode = dev?.DeviceCode;

        if (string.IsNullOrEmpty(gateName) && targetGateId.HasValue)
        {
            var g = await _db.Gates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == targetGateId.Value);
            gateName = g?.GateName;
            gateLocation ??= g?.Location;
        }

        return new AttendanceEventDto
        {
            Id = rawEvent.Id,
            EmployeeId = rawEvent.EmployeeId,
            ArmyNumber = rawEvent.ArmyNumber,
            EmployeeName = employee.Name,
            Rank = employee.Rank,
            Direction = rawEvent.Direction.ToString(),
            EventTime = rawEvent.EventTime,
            GateName = gateName,
            GateLocation = gateLocation,
            DeviceCode = deviceCode,
            ConfidenceScore = rawEvent.ConfidenceScore,
            IsSimulated = rawEvent.IsSimulated
        };
    }

    public async Task<bool> CorrectAttendanceAsync(AttendanceCorrectionRequestDto dto, string username)
    {
        var session = await _db.AttendanceSessions.Include(s => s.Employee).FirstOrDefaultAsync(s => s.Id == dto.AttendanceSessionId);
        if (session == null) return false;

        var correction = new AttendanceCorrection
        {
            AttendanceSessionId = session.Id,
            EmployeeId = session.EmployeeId,
            OldInTime = session.FirstInTime,
            NewInTime = dto.NewInTime,
            OldOutTime = session.LastOutTime,
            NewOutTime = dto.NewOutTime,
            Reason = dto.Reason,
            CorrectedBy = username,
            CorrectedAt = IstClock.Now,
            ApprovedBy = username
        };

        session.FirstInTime = dto.NewInTime ?? session.FirstInTime;
        session.LastOutTime = dto.NewOutTime ?? session.LastOutTime;
        session.IsCorrected = true;
        session.CorrectionReason = dto.Reason;

        if (session.FirstInTime != null && session.LastOutTime != null)
        {
            var duration = session.LastOutTime.Value - session.FirstInTime.Value;
            session.TotalHoursWorked = Math.Max(0, duration.TotalHours);
            session.IsMissingOut = false;
        }

        _db.AttendanceCorrections.Add(correction);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "CORRECT_ATTENDANCE", "AttendanceSession", session.Id.ToString(),
            System.Text.Json.JsonSerializer.Serialize(new { OldIn = correction.OldInTime, OldOut = correction.OldOutTime }),
            System.Text.Json.JsonSerializer.Serialize(new { NewIn = session.FirstInTime, NewOut = session.LastOutTime }),
            dto.Reason, null);

        return true;
    }

    public async Task<List<AttendanceSessionDto>> GetTodayAttendanceSummaryAsync()
    {
        var today = IstClock.Today;
        var list = await _db.AttendanceSessions.AsNoTracking()
            .Include(s => s.Employee)
            .Include(s => s.Shift)
            .Where(s => s.Date == today)
            .OrderByDescending(s => s.FirstInTime)
            .Take(50)
            .ToListAsync();

        return list.Select(s => new AttendanceSessionDto
        {
            Id = s.Id,
            EmployeeId = s.EmployeeId,
            ArmyNumber = s.ArmyNumber,
            EmployeeName = s.Employee?.Name ?? string.Empty,
            Rank = s.Employee?.Rank ?? string.Empty,
            UnitBranch = s.Employee?.UnitBranch ?? string.Empty,
            Date = s.Date,
            ShiftName = s.Shift?.ShiftName,
            FirstInTime = s.FirstInTime,
            LastOutTime = s.LastOutTime,
            TotalHoursWorked = Math.Round(s.TotalHoursWorked, 2),
            Status = s.Status.ToString(),
            IsLate = s.IsLate,
            IsMissingOut = s.IsMissingOut,
            IsCorrected = s.IsCorrected
        }).ToList();
    }
}
