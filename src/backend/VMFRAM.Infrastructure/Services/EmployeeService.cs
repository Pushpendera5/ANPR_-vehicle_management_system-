using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Infrastructure.Services;

public class EmployeeService : IEmployeeService
{
    private readonly VmframDbContext _db;
    private readonly IAuditService _audit;
    private readonly IMivantaBiofaceService? _biofaceService;

    public EmployeeService(VmframDbContext db, IAuditService audit, IMivantaBiofaceService? biofaceService = null)
    {
        _db = db;
        _audit = audit;
        _biofaceService = biofaceService;
    }

    public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(string? search, string? department, string? status, int page, int pageSize)
    {
        var query = _db.Employees.AsNoTracking().Include(e => e.Department).Include(e => e.Shift).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpper();
            query = query.Where(e => e.ArmyNumber.Contains(term) ||
                                     e.Name.Contains(term) ||
                                     e.Rank.Contains(term) ||
                                     e.UnitBranch.Contains(term) ||
                                     e.Appointment.Contains(term) ||
                                     e.MobileNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(e => e.UnitBranch.Contains(department) || (e.Department != null && e.Department.UnitName.Contains(department)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<EmployeeAuthorizationStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(e => e.AuthorizationStatus == parsedStatus);
            }
        }

        var total = await query.CountAsync();
        var employees = await query
            .OrderBy(e => e.SrNo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var today = IstClock.Today;
        var empIds = employees.Select(e => e.Id).ToList();

        var sessions = await _db.AttendanceSessions
            .AsNoTracking()
            .Where(s => empIds.Contains(s.EmployeeId) && s.Date == today && !s.IsDeleted)
            .Select(s => new { s.EmployeeId, s.FirstInTime, s.LastOutTime })
            .ToListAsync();

        var dtos = employees.Select(e =>
        {
            var session = sessions.FirstOrDefault(s => s.EmployeeId == e.Id);

            return new EmployeeDto
            {
                Id = e.Id,
                SrNo = e.SrNo,
                ArmyNumber = e.ArmyNumber,
                Rank = e.Rank,
                Name = e.Name,
                UnitBranch = e.UnitBranch,
                Appointment = e.Appointment,
                MobileNumber = e.MobileNumber,
                AuthorizationStatus = e.AuthorizationStatus.ToString(),
                EmployeeStatus = e.EmployeeStatus,
                InTime = session?.FirstInTime,
                OutTime = session?.LastOutTime,
                FaceEnrollmentReference = e.FaceEnrollmentReference,
                FaceEnrollmentStatus = e.FaceEnrollmentStatus.ToString(),
                FaceSyncAt = e.FaceSyncAt,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department?.UnitName,
                ShiftId = e.ShiftId,
                ShiftName = e.Shift?.ShiftName,
                DeactivationReason = e.DeactivationReason,
                CreatedAt = e.CreatedAt
            };
        }).ToList();

        return new PagedResult<EmployeeDto>(dtos, total, page, pageSize);
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(Guid id)
    {
        var e = await _db.Employees.AsNoTracking().Include(x => x.Department).Include(x => x.Shift).FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) return null;

        var today = IstClock.Today;
        var session = await _db.AttendanceSessions.AsNoTracking().FirstOrDefaultAsync(s => s.EmployeeId == e.Id && s.Date == today);

        return new EmployeeDto
        {
            Id = e.Id,
            SrNo = e.SrNo,
            ArmyNumber = e.ArmyNumber,
            Rank = e.Rank,
            Name = e.Name,
            UnitBranch = e.UnitBranch,
            Appointment = e.Appointment,
            MobileNumber = e.MobileNumber,
            AuthorizationStatus = e.AuthorizationStatus.ToString(),
            EmployeeStatus = e.EmployeeStatus,
            InTime = session?.FirstInTime,
            OutTime = session?.LastOutTime,
            FaceEnrollmentReference = e.FaceEnrollmentReference,
            FaceEnrollmentStatus = e.FaceEnrollmentStatus.ToString(),
            FaceSyncAt = e.FaceSyncAt,
            DepartmentId = e.DepartmentId,
            DepartmentName = e.Department?.UnitName,
            ShiftId = e.ShiftId,
            ShiftName = e.Shift?.ShiftName,
            DeactivationReason = e.DeactivationReason,
            CreatedAt = e.CreatedAt
        };
    }

    public async Task<EmployeeDto?> GetEmployeeByArmyNumberAsync(string armyNumber)
    {
        var e = await _db.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.ArmyNumber == armyNumber.Trim().ToUpper());
        if (e == null) return null;
        return await GetEmployeeByIdAsync(e.Id);
    }

    public async Task<EmployeeDto> RegisterEmployeeAsync(CreateEmployeeDto dto, string username)
    {
        var armyNum = dto.ArmyNumber.Trim().ToUpper();
        var existing = await _db.Employees.AnyAsync(e => e.ArmyNumber == armyNum);
        if (existing)
        {
            throw new InvalidOperationException($"Employee with Army Number {armyNum} is already registered.");
        }

        var maxSr = await _db.Employees.MaxAsync(e => (int?)e.SrNo) ?? 0;

        var employee = new Employee
        {
            SrNo = maxSr + 1,
            ArmyNumber = armyNum,
            Rank = dto.Rank.Trim(),
            Name = dto.Name.Trim(),
            UnitBranch = dto.UnitBranch.Trim(),
            Appointment = dto.Appointment.Trim(),
            MobileNumber = dto.MobileNumber.Trim(),
            AuthorizationStatus = EmployeeAuthorizationStatus.Authorized,
            EmployeeStatus = "Active",
            FaceEnrollmentReference = dto.FaceEnrollmentReference,
            FaceEnrollmentStatus = !string.IsNullOrWhiteSpace(dto.FaceEnrollmentReference) ? FaceEnrollmentStatus.Enrolled : FaceEnrollmentStatus.NotEnrolled,
            FaceSyncAt = !string.IsNullOrWhiteSpace(dto.FaceEnrollmentReference) ? IstClock.Now : null,
            DepartmentId = dto.DepartmentId,
            ShiftId = dto.ShiftId,
            CreatedBy = username,
            CreatedAt = IstClock.Now
        };

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "REGISTER_EMPLOYEE", "Employee", employee.Id.ToString(),
            null, System.Text.Json.JsonSerializer.Serialize(new { employee.ArmyNumber, employee.Rank, employee.Name, employee.UnitBranch }),
            "Registered new military personnel / employee", null);

        return (await GetEmployeeByIdAsync(employee.Id))!;
    }

    public async Task<EmployeeDto> UpdateEmployeeAsync(Guid id, UpdateEmployeeDto dto, string username)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) throw new KeyNotFoundException("Employee not found.");

        var armyNum = dto.ArmyNumber.Trim().ToUpper();
        if (employee.ArmyNumber != armyNum)
        {
            var conflict = await _db.Employees.AnyAsync(e => e.Id != id && e.ArmyNumber == armyNum);
            if (conflict) throw new InvalidOperationException($"Army Number {armyNum} is already in use.");
        }

        var oldSnapshot = System.Text.Json.JsonSerializer.Serialize(new { employee.ArmyNumber, employee.Rank, employee.Name, employee.UnitBranch });

        employee.ArmyNumber = armyNum;
        employee.Rank = dto.Rank.Trim();
        employee.Name = dto.Name.Trim();
        employee.UnitBranch = dto.UnitBranch.Trim();
        employee.Appointment = dto.Appointment.Trim();
        employee.MobileNumber = dto.MobileNumber.Trim();
        if (!string.IsNullOrWhiteSpace(dto.FaceEnrollmentReference))
        {
            employee.FaceEnrollmentReference = dto.FaceEnrollmentReference;
            employee.FaceEnrollmentStatus = FaceEnrollmentStatus.Enrolled;
            employee.FaceSyncAt = IstClock.Now;
        }
        employee.DepartmentId = dto.DepartmentId;
        employee.ShiftId = dto.ShiftId;
        employee.UpdatedBy = username;
        employee.UpdatedAt = IstClock.Now;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "UPDATE_EMPLOYEE", "Employee", employee.Id.ToString(),
            oldSnapshot,
            System.Text.Json.JsonSerializer.Serialize(new { employee.ArmyNumber, employee.Rank, employee.Name, employee.UnitBranch }),
            "Employee details updated", null);

        return (await GetEmployeeByIdAsync(employee.Id))!;
    }

    public async Task<bool> DeleteEmployeeAsync(Guid id, string username)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return false;

        employee.IsDeleted = true;
        employee.DeletedAt = IstClock.Now;
        employee.DeletedBy = username;

        await _db.SaveChangesAsync();

        // Automatically delete credentials and face data from physical Face Machine
        try
        {
            int? enrollId = null;
            if (int.TryParse(employee.FaceEnrollmentReference, out var refId) && refId > 0)
            {
                enrollId = refId;
            }
            await _biofaceService.DeletePersonAsync(employee.ArmyNumber, enrollId);
        }
        catch
        {
            // Logging occurs inside service; do not block soft delete
        }

        await _audit.LogAsync(null, username, "DELETE_EMPLOYEE", "Employee", employee.Id.ToString(), null, "Deleted", "Employee deleted/archived and deleted from Face Machine", null);
        return true;
    }

    public async Task<bool> ActivateEmployeeAsync(Guid id, string username)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return false;

        employee.AuthorizationStatus = EmployeeAuthorizationStatus.Authorized;
        employee.EmployeeStatus = "Active";
        employee.DeactivationReason = null;
        employee.UpdatedBy = username;
        employee.UpdatedAt = IstClock.Now;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(null, username, "ACTIVATE_EMPLOYEE", "Employee", employee.Id.ToString(), null, "Authorized", "Employee authorized/activated", null);
        return true;
    }

    public async Task<bool> DeactivateEmployeeAsync(Guid id, string reason, string username)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return false;

        employee.AuthorizationStatus = EmployeeAuthorizationStatus.Unauthorized;
        employee.EmployeeStatus = "Inactive";
        employee.DeactivationReason = reason;
        employee.DeactivatedBy = username;
        employee.DeactivatedAt = IstClock.Now;
        employee.UpdatedBy = username;
        employee.UpdatedAt = IstClock.Now;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(null, username, "DEACTIVATE_EMPLOYEE", "Employee", employee.Id.ToString(), null, "Unauthorized", reason, null);
        return true;
    }

    public async Task<PagedResult<AttendanceEventDto>> GetEmployeeAttendanceHistoryAsync(Guid employeeId, int page, int pageSize)
    {
        var query = _db.AttendanceEvents.AsNoTracking().Include(ae => ae.Employee).Include(ae => ae.Gate).Include(ae => ae.Device)
            .Where(ae => ae.EmployeeId == employeeId);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(ae => ae.EventTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = items.Select(ae => new AttendanceEventDto
        {
            Id = ae.Id,
            EmployeeId = ae.EmployeeId,
            ArmyNumber = ae.ArmyNumber,
            EmployeeName = ae.Employee?.Name ?? string.Empty,
            Rank = ae.Employee?.Rank ?? string.Empty,
            Direction = ae.Direction.ToString(),
            EventTime = ae.EventTime,
            GateName = ae.Gate?.GateName,
            DeviceCode = ae.Device?.DeviceCode,
            ConfidenceScore = ae.ConfidenceScore,
            IsSimulated = ae.IsSimulated
        }).ToList();

        return new PagedResult<AttendanceEventDto>(dtos, total, page, pageSize);
    }
}
