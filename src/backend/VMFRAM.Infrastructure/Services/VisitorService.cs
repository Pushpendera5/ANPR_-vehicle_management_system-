using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Infrastructure.Services;

public class VisitorService : IVisitorService
{
    private readonly VmframDbContext _db;
    private readonly IAuditService _audit;
    private readonly IMivantaBiofaceService? _biofaceService;
    private readonly INotificationService? _notificationService;

    public VisitorService(
        VmframDbContext db,
        IAuditService audit,
        IMivantaBiofaceService? biofaceService = null,
        INotificationService? notificationService = null)
    {
        _db = db;
        _audit = audit;
        _biofaceService = biofaceService;
        _notificationService = notificationService;
    }

    public async Task<PagedResult<VisitorDto>> GetVisitorsAsync(
        string? search, string? status, bool? expiringSoon, bool? currentlyInside, int page, int pageSize)
    {
        var query = _db.Visitors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(v => v.Name.Contains(term) ||
                                     v.IdNumber.Contains(term) ||
                                     v.MobileNumber.Contains(term) ||
                                     v.MeetingWithWhom.Contains(term) ||
                                     v.Purpose.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<VisitorAuthorizationStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(v => v.AuthorizationStatus == parsedStatus);
            }
        }

        var now = IstClock.Now;

        if (expiringSoon == true)
        {
            var threshold = now.AddHours(24);
            query = query.Where(v => v.PermissionValidUntil >= now && v.PermissionValidUntil <= threshold);
        }

        if (currentlyInside == true)
        {
            query = query.Where(v => _db.VisitorVisits.Any(vv => vv.VisitorId == v.Id && vv.Status == VisitorVisitStatus.Inside && !vv.IsDeleted));
        }

        var total = await query.CountAsync();
        var visitors = await query
            .OrderBy(v => v.SrNo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var visitorIds = visitors.Select(v => v.Id).ToList();

        var visits = await _db.VisitorVisits
            .AsNoTracking()
            .Where(v => visitorIds.Contains(v.VisitorId) && !v.IsDeleted)
            .OrderByDescending(v => v.InTime)
            .Select(v => new { v.VisitorId, v.InTime, v.OutTime, v.Status })
            .ToListAsync();

        var dtos = visitors.Select(v =>
        {
            var visitorVisits = visits.Where(vv => vv.VisitorId == v.Id).ToList();
            var latestVisit = visitorVisits.FirstOrDefault();
            var activeVisit = visitorVisits.FirstOrDefault(vv => vv.Status == VisitorVisitStatus.Inside);

            var isExpired = v.PermissionValidUntil < now;
            var isSoon = v.PermissionValidUntil >= now && v.PermissionValidUntil <= now.AddHours(24);

            return new VisitorDto
            {
                Id = v.Id,
                SrNo = v.SrNo,
                Name = v.Name,
                IdNumber = v.IdNumber,
                IdType = v.IdType,
                MobileNumber = v.MobileNumber,
                Purpose = v.Purpose,
                MeetingWithWhom = v.MeetingWithWhom,
                HostDepartment = v.HostDepartment,
                InTime = activeVisit?.InTime ?? latestVisit?.InTime,
                OutTime = activeVisit != null ? null : latestVisit?.OutTime,
                AuthorizationStatus = isExpired ? "Expired" : v.AuthorizationStatus.ToString(),
                PermissionValidFrom = v.PermissionValidFrom,
                PermissionValidUntil = v.PermissionValidUntil,
                VisitorStatus = v.VisitorStatus,
                IsCurrentlyInside = activeVisit != null,
                IsExpiringSoon = isSoon,
                IsExpired = isExpired,
                PhotoUrl = v.PhotoUrl,
                Remarks = v.Remarks,
                CreatedAt = v.CreatedAt
            };
        }).ToList();

        return new PagedResult<VisitorDto>(dtos, total, page, pageSize);
    }

    public async Task<VisitorDto?> GetVisitorByIdAsync(Guid id)
    {
        var v = await _db.Visitors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (v == null) return null;

        var visits = await _db.VisitorVisits
            .AsNoTracking()
            .Where(vv => vv.VisitorId == v.Id)
            .OrderByDescending(vv => vv.InTime)
            .ToListAsync();

        var latestVisit = visits.FirstOrDefault();
        var activeVisit = visits.FirstOrDefault(vv => vv.Status == VisitorVisitStatus.Inside);

        var now = IstClock.Now;
        var isExpired = v.PermissionValidUntil < now;
        var isSoon = v.PermissionValidUntil >= now && v.PermissionValidUntil <= now.AddHours(24);

        return new VisitorDto
        {
            Id = v.Id,
            SrNo = v.SrNo,
            Name = v.Name,
            IdNumber = v.IdNumber,
            IdType = v.IdType,
            MobileNumber = v.MobileNumber,
            Purpose = v.Purpose,
            MeetingWithWhom = v.MeetingWithWhom,
            HostDepartment = v.HostDepartment,
            InTime = activeVisit?.InTime ?? latestVisit?.InTime,
            OutTime = activeVisit != null ? null : latestVisit?.OutTime,
            AuthorizationStatus = isExpired ? "Expired" : v.AuthorizationStatus.ToString(),
            PermissionValidFrom = v.PermissionValidFrom,
            PermissionValidUntil = v.PermissionValidUntil,
            VisitorStatus = v.VisitorStatus,
            IsCurrentlyInside = activeVisit != null,
            IsExpiringSoon = isSoon,
            IsExpired = isExpired,
            PhotoUrl = v.PhotoUrl,
            FaceEnrollmentReference = v.FaceEnrollmentReference,
            Remarks = v.Remarks,
            CreatedAt = v.CreatedAt
        };
    }

    public async Task<VisitorDto> RegisterVisitorAsync(CreateVisitorDto dto, string username)
    {
        var maxSr = await _db.Visitors.MaxAsync(v => (int?)v.SrNo) ?? 0;

        DateTimeOffset validFrom = dto.PermissionValidFrom ?? IstClock.Now;
        DateTimeOffset validUntil;

        // Support configurable preset duration: 4 days, 5 days, or custom
        if (dto.PresetDurationDays.HasValue && dto.PresetDurationDays.Value > 0)
        {
            validUntil = validFrom.AddDays(dto.PresetDurationDays.Value);
        }
        else if (dto.PermissionValidUntil.HasValue)
        {
            validUntil = dto.PermissionValidUntil.Value;
        }
        else
        {
            validUntil = validFrom.AddHours(12); // Default single-day pass
        }

        var visitor = new Visitor
        {
            SrNo = maxSr + 1,
            Name = dto.Name.Trim(),
            IdNumber = dto.IdNumber.Trim().ToUpper(),
            IdType = dto.IdType.Trim(),
            MobileNumber = dto.MobileNumber.Trim(),
            Purpose = dto.Purpose.Trim(),
            MeetingWithWhom = dto.MeetingWithWhom.Trim(),
            HostDepartment = dto.HostDepartment?.Trim(),
            AuthorizationStatus = dto.AutoAuthorize ? VisitorAuthorizationStatus.Authorized : VisitorAuthorizationStatus.Pending,
            PermissionValidFrom = validFrom,
            PermissionValidUntil = validUntil,
            VisitorStatus = "Active",
            FaceEnrollmentReference = dto.FaceEnrollmentReference,
            Remarks = dto.Remarks,
            CreatedBy = username,
            CreatedAt = IstClock.Now
        };

        _db.Visitors.Add(visitor);

        // Record initial Pending approval request for the designated host/approver
        var approval = new VisitorApproval
        {
            VisitorId = visitor.Id,
            ApproverName = !string.IsNullOrWhiteSpace(visitor.MeetingWithWhom) ? visitor.MeetingWithWhom : "Security Supervisor",
            ApproverRole = "Designated Approver",
            Status = ApprovalStatus.Pending,
            ApprovalType = "Host / Supervisor Security Clearance",
            DecisionTime = IstClock.Now,
            Comments = "Registration submitted. Awaiting approval.",
            CreatedBy = username
        };
        _db.VisitorApprovals.Add(approval);

        await _db.SaveChangesAsync();

        if (_notificationService != null && !string.IsNullOrWhiteSpace(visitor.MeetingWithWhom))
        {
            try
            {
                await _notificationService.NotifyHostForVisitorPassAsync(
                    visitor.MeetingWithWhom,
                    visitor.Name,
                    visitor.MobileNumber,
                    visitor.Purpose,
                    $"PASS-{visitor.SrNo:D4}",
                    visitor.Id);
            }
            catch
            {
                // Non-blocking notification dispatch
            }
        }

        await _audit.LogAsync(
            null, username, "REGISTER_VISITOR", "Visitor", visitor.Id.ToString(),
            null, System.Text.Json.JsonSerializer.Serialize(new { visitor.Name, visitor.IdNumber, visitor.PermissionValidUntil, Approver = approval.ApproverName }),
            $"Registered visitor awaiting approval from {approval.ApproverName}", null);

        return (await GetVisitorByIdAsync(visitor.Id))!;
    }

    public async Task<VisitorDto> UpdateVisitorAsync(Guid id, UpdateVisitorDto dto, string username)
    {
        var visitor = await _db.Visitors.FirstOrDefaultAsync(v => v.Id == id);
        if (visitor == null) throw new KeyNotFoundException("Visitor not found.");

        var oldSnapshot = System.Text.Json.JsonSerializer.Serialize(new { visitor.Name, visitor.IdNumber, visitor.PermissionValidUntil });

        visitor.Name = dto.Name.Trim();
        visitor.IdNumber = dto.IdNumber.Trim().ToUpper();
        visitor.IdType = dto.IdType.Trim();
        visitor.MobileNumber = dto.MobileNumber.Trim();
        visitor.Purpose = dto.Purpose.Trim();
        visitor.MeetingWithWhom = dto.MeetingWithWhom.Trim();
        visitor.HostDepartment = dto.HostDepartment?.Trim();
        visitor.PermissionValidFrom = dto.PermissionValidFrom;
        visitor.PermissionValidUntil = dto.PermissionValidUntil;
        if (!string.IsNullOrWhiteSpace(dto.FaceEnrollmentReference))
        {
            visitor.FaceEnrollmentReference = dto.FaceEnrollmentReference;
        }
        visitor.Remarks = dto.Remarks;
        visitor.UpdatedBy = username;
        visitor.UpdatedAt = IstClock.Now;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "UPDATE_VISITOR", "Visitor", visitor.Id.ToString(),
            oldSnapshot,
            System.Text.Json.JsonSerializer.Serialize(new { visitor.Name, visitor.IdNumber, visitor.PermissionValidUntil }),
            "Updated visitor details and permission duration", null);

        return (await GetVisitorByIdAsync(visitor.Id))!;
    }

    public async Task<bool> DeleteVisitorAsync(Guid id, string username)
    {
        var visitor = await _db.Visitors.FirstOrDefaultAsync(v => v.Id == id);
        if (visitor == null) return false;

        visitor.IsDeleted = true;
        visitor.DeletedAt = IstClock.Now;
        visitor.DeletedBy = username;

        await _db.SaveChangesAsync();

        // Automatically delete credentials and face data from physical Face Machine
        try
        {
            int? enrollId = null;
            if (int.TryParse(visitor.FaceEnrollmentReference, out var refId) && refId > 0)
            {
                enrollId = refId;
            }
            await _biofaceService.DeletePersonAsync(visitor.IdNumber, enrollId);
        }
        catch
        {
            // Handled inside bioface service
        }

        await _audit.LogAsync(null, username, "DELETE_VISITOR", "Visitor", visitor.Id.ToString(), null, "Deleted", "Visitor deleted/archived and deleted from Face Machine", null);
        return true;
    }

    public async Task<bool> ApproveVisitorAsync(Guid id, VisitorApprovalActionDto dto, string username)
    {
        var visitor = await _db.Visitors.FirstOrDefaultAsync(v => v.Id == id);
        if (visitor == null) return false;

        visitor.AuthorizationStatus = VisitorAuthorizationStatus.Authorized;
        visitor.UpdatedBy = username;
        visitor.UpdatedAt = IstClock.Now;

        var approval = new VisitorApproval
        {
            VisitorId = visitor.Id,
            ApproverName = string.IsNullOrWhiteSpace(dto.ApproverName) ? username : dto.ApproverName,
            ApproverRole = "Security Supervisor",
            Status = ApprovalStatus.Approved,
            ApprovalType = "Security Clearance",
            DecisionTime = IstClock.Now,
            Comments = dto.Comments,
            CreatedBy = username
        };

        _db.VisitorApprovals.Add(approval);
        await _db.SaveChangesAsync();

        if (_notificationService != null && !string.IsNullOrWhiteSpace(visitor.MeetingWithWhom))
        {
            try
            {
                await _notificationService.NotifyHostForVisitorPassAsync(
                    visitor.MeetingWithWhom,
                    visitor.Name,
                    visitor.MobileNumber,
                    visitor.Purpose,
                    $"PASS-{visitor.SrNo:D4}",
                    visitor.Id);
            }
            catch
            {
                // Non-blocking
            }
        }

        await _audit.LogAsync(
            null, username, "APPROVE_VISITOR", "Visitor", visitor.Id.ToString(),
            "Pending", "Authorized", dto.Comments, null);

        return true;
    }

    public async Task<bool> RejectVisitorAsync(Guid id, VisitorApprovalActionDto dto, string username)
    {
        var visitor = await _db.Visitors.FirstOrDefaultAsync(v => v.Id == id);
        if (visitor == null) return false;

        visitor.AuthorizationStatus = VisitorAuthorizationStatus.Rejected;
        visitor.UpdatedBy = username;
        visitor.UpdatedAt = IstClock.Now;

        var approval = new VisitorApproval
        {
            VisitorId = visitor.Id,
            ApproverName = string.IsNullOrWhiteSpace(dto.ApproverName) ? username : dto.ApproverName,
            ApproverRole = "Security Supervisor",
            Status = ApprovalStatus.Rejected,
            ApprovalType = "Security Clearance",
            DecisionTime = IstClock.Now,
            Comments = dto.Comments,
            CreatedBy = username
        };

        _db.VisitorApprovals.Add(approval);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "REJECT_VISITOR", "Visitor", visitor.Id.ToString(),
            "Pending", "Rejected", dto.Comments, null);

        return true;
    }

    public async Task<VisitorVisitDto> CheckInVisitorAsync(CheckInVisitorDto dto, string username)
    {
        var visitor = await _db.Visitors.FirstOrDefaultAsync(v => v.Id == dto.VisitorId);
        if (visitor == null) throw new KeyNotFoundException("Visitor not found.");

        var now = IstClock.Now;

        // Rule: Check approval status
        if (visitor.AuthorizationStatus != VisitorAuthorizationStatus.Authorized)
        {
            throw new InvalidOperationException($"Visitor entry denied: Status is '{visitor.AuthorizationStatus}'. Only Authorized visitors can enter.");
        }

        // Rule: Check permission validity date/time
        if (now < visitor.PermissionValidFrom)
        {
            throw new InvalidOperationException($"Visitor entry denied: Permission is not yet valid until {visitor.PermissionValidFrom:g}.");
        }
        if (now > visitor.PermissionValidUntil)
        {
            throw new InvalidOperationException($"Visitor entry denied: Permission expired on {visitor.PermissionValidUntil:g}.");
        }

        // Rule: Prevent duplicate check-in (if already inside)
        var currentlyInside = await _db.VisitorVisits.AnyAsync(vv => vv.VisitorId == visitor.Id && vv.Status == VisitorVisitStatus.Inside);
        if (currentlyInside)
        {
            throw new InvalidOperationException("Visitor is already inside. Multiple active entries are prohibited.");
        }

        Gate? gate = null;
        if (dto.GateId.HasValue)
        {
            gate = await _db.Gates.FindAsync(dto.GateId.Value);
        }
        if (gate == null)
        {
            gate = await _db.Gates.FirstOrDefaultAsync(g => g.IsActive);
        }

        string gateName = gate?.GateName ?? "Main Gate 1 (HQ Entry)";
        Guid? gateId = gate?.Id ?? dto.GateId;

        var visitCount = await _db.VisitorVisits.CountAsync() + 1;
        var visitNumber = $"VIS-{IstClock.DateTimeNow:yyyyMMdd}-{visitCount:D4}";
        var passNumber = string.IsNullOrWhiteSpace(dto.PassNumber) ? $"PASS-{visitCount:D3}" : dto.PassNumber;

        var visit = new VisitorVisit
        {
            VisitorId = visitor.Id,
            VisitNumber = visitNumber,
            PassNumber = passNumber,
            GateId = gateId,
            GateName = gateName,
            HostName = visitor.MeetingWithWhom,
            Purpose = visitor.Purpose,
            InTime = now,
            Status = VisitorVisitStatus.Inside,
            EnteredBy = username,
            VehicleNumber = dto.VehicleNumber,
            Remarks = dto.Remarks,
            CreatedBy = username
        };

        _db.VisitorVisits.Add(visit);
        await _db.SaveChangesAsync();

        if (_notificationService != null && !string.IsNullOrWhiteSpace(visitor.MeetingWithWhom))
        {
            try
            {
                await _notificationService.NotifyHostForVisitorCheckInAsync(
                    visitor.MeetingWithWhom,
                    visitor.Name,
                    gateName,
                    visit.PassNumber,
                    visit.Id);
            }
            catch
            {
                // Non-blocking notification dispatch
            }
        }

        await _audit.LogAsync(
            null, username, "VISITOR_CHECK_IN", "VisitorVisit", visit.Id.ToString(),
            null, System.Text.Json.JsonSerializer.Serialize(new { visit.VisitNumber, visit.PassNumber, visitor.Name }),
            $"Visitor checked in through gate {gateName}", null);

        return new VisitorVisitDto
        {
            Id = visit.Id,
            VisitorId = visitor.Id,
            VisitorName = visitor.Name,
            VisitorIdNumber = visitor.IdNumber,
            VisitNumber = visit.VisitNumber,
            PassNumber = visit.PassNumber,
            GateId = visit.GateId,
            GateName = visit.GateName,
            GateLocation = gate?.Location ?? "South Perimeter Base Entrance",
            HostName = visit.HostName,
            Purpose = visit.Purpose,
            InTime = visit.InTime,
            Status = visit.Status.ToString(),
            EnteredBy = visit.EnteredBy,
            VehicleNumber = visit.VehicleNumber,
            Remarks = visit.Remarks
        };
    }

    public async Task<VisitorVisitDto> CheckOutVisitorAsync(Guid visitId, CheckOutVisitorDto dto, string username)
    {
        var visit = await _db.VisitorVisits.Include(v => v.Visitor).Include(v => v.Gate).FirstOrDefaultAsync(vv => vv.Id == visitId);
        if (visit == null) throw new KeyNotFoundException("Visit not found.");

        if (visit.Status != VisitorVisitStatus.Inside)
        {
            throw new InvalidOperationException("Visit is already closed or checked out.");
        }

        var now = IstClock.Now;
        visit.OutTime = now;
        visit.Status = VisitorVisitStatus.Completed;
        visit.ExitedBy = username;
        if (!string.IsNullOrWhiteSpace(dto.Remarks))
        {
            visit.Remarks = (visit.Remarks + " | " + dto.Remarks).Trim(' ', '|');
        }

        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "VISITOR_CHECK_OUT", "VisitorVisit", visit.Id.ToString(),
            "Inside", "Completed", dto.Remarks, null);

        return new VisitorVisitDto
        {
            Id = visit.Id,
            VisitorId = visit.VisitorId,
            VisitorName = visit.Visitor?.Name ?? string.Empty,
            VisitorIdNumber = visit.Visitor?.IdNumber ?? string.Empty,
            VisitNumber = visit.VisitNumber,
            PassNumber = visit.PassNumber,
            GateId = visit.GateId,
            GateName = visit.Gate?.GateName ?? visit.GateName,
            GateLocation = visit.Gate?.Location ?? "South Perimeter Base Entrance",
            HostName = visit.HostName,
            Purpose = visit.Purpose,
            InTime = visit.InTime,
            OutTime = visit.OutTime,
            Status = visit.Status.ToString(),
            EnteredBy = visit.EnteredBy,
            ExitedBy = visit.ExitedBy,
            VehicleNumber = visit.VehicleNumber,
            Remarks = visit.Remarks
        };
    }

    public async Task<PagedResult<VisitorVisitDto>> GetVisitorVisitsAsync(
        Guid? visitorId,
        string? search = null,
        DateTimeOffset? fromDate = null,
        DateTimeOffset? toDate = null,
        string? status = null,
        Guid? gateId = null,
        int page = 1,
        int pageSize = 15)
    {
        var query = _db.VisitorVisits.AsNoTracking().Include(v => v.Visitor).Include(v => v.Gate).AsQueryable();
        if (visitorId.HasValue)
        {
            query = query.Where(v => v.VisitorId == visitorId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(v =>
                (v.PassNumber != null && v.PassNumber.Contains(term)) ||
                v.VisitNumber.Contains(term) ||
                (v.Visitor != null && (v.Visitor.Name.Contains(term) || v.Visitor.IdNumber.Contains(term) || v.Visitor.MobileNumber.Contains(term) || (v.Visitor.HostDepartment != null && v.Visitor.HostDepartment.Contains(term)))) ||
                v.HostName.Contains(term) ||
                v.Purpose.Contains(term) ||
                (v.VehicleNumber != null && v.VehicleNumber.Contains(term)) ||
                (v.GateName != null && v.GateName.Contains(term)));
        }

        if (fromDate.HasValue)
        {
            var from = fromDate.Value.ToIst();
            query = query.Where(v => v.InTime >= from);
        }

        if (toDate.HasValue)
        {
            var to = toDate.Value.ToIst();
            if (to.TimeOfDay == TimeSpan.Zero)
            {
                to = to.Date.AddDays(1).AddTicks(-1);
            }
            query = query.Where(v => v.InTime <= to);
        }

        if (gateId.HasValue)
        {
            query = query.Where(v => v.GateId == gateId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<VisitorVisitStatus>(status, true, out var st))
            {
                query = query.Where(v => v.Status == st);
            }
        }

        var total = await query.CountAsync();
        var visits = await query
            .OrderByDescending(v => v.InTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = visits.Select(v => new VisitorVisitDto
        {
            Id = v.Id,
            VisitorId = v.VisitorId,
            VisitorName = v.Visitor?.Name ?? string.Empty,
            VisitorIdNumber = v.Visitor?.IdNumber ?? string.Empty,
            VisitNumber = v.VisitNumber,
            PassNumber = v.PassNumber,
            GateId = v.GateId,
            GateName = v.Gate?.GateName ?? (!string.IsNullOrEmpty(v.GateName) ? v.GateName : "Main Gate 1 (HQ Entry)"),
            GateLocation = v.Gate?.Location ?? "South Perimeter Base Entrance",
            HostName = v.HostName,
            Purpose = v.Purpose,
            InTime = v.InTime,
            OutTime = v.OutTime,
            Status = v.Status.ToString(),
            EnteredBy = v.EnteredBy,
            ExitedBy = v.ExitedBy,
            VehicleNumber = v.VehicleNumber,
            Remarks = v.Remarks,
            IdType = v.Visitor?.IdType ?? "—",
            MobileNumber = v.Visitor?.MobileNumber ?? "—",
            HostDepartment = v.Visitor?.HostDepartment ?? "—"
        }).ToList();

        return new PagedResult<VisitorVisitDto>(dtos, total, page, pageSize);
    }

    public async Task<List<VisitorDto>> GetExpiringPermissionsAsync(int daysThreshold)
    {
        var now = IstClock.Now;
        var limit = now.AddDays(daysThreshold);

        var list = await _db.Visitors
            .AsNoTracking()
            .Where(v => v.PermissionValidUntil >= now && v.PermissionValidUntil <= limit)
            .OrderBy(v => v.PermissionValidUntil)
            .ToListAsync();

        return list.Select(v => new VisitorDto
        {
            Id = v.Id,
            SrNo = v.SrNo,
            Name = v.Name,
            IdNumber = v.IdNumber,
            MobileNumber = v.MobileNumber,
            Purpose = v.Purpose,
            MeetingWithWhom = v.MeetingWithWhom,
            AuthorizationStatus = v.AuthorizationStatus.ToString(),
            PermissionValidFrom = v.PermissionValidFrom,
            PermissionValidUntil = v.PermissionValidUntil,
            IsExpiringSoon = true
        }).ToList();
    }

    public async Task<List<VisitorVisitDto>> GetCurrentlyInsideVisitorsAsync()
    {
        var visits = await _db.VisitorVisits
            .AsNoTracking()
            .Include(v => v.Visitor)
            .Include(v => v.Gate)
            .Where(vv => vv.Status == VisitorVisitStatus.Inside)
            .OrderByDescending(vv => vv.InTime)
            .ToListAsync();

        return visits.Select(v => new VisitorVisitDto
        {
            Id = v.Id,
            VisitorId = v.VisitorId,
            VisitorName = v.Visitor?.Name ?? string.Empty,
            VisitorIdNumber = v.Visitor?.IdNumber ?? string.Empty,
            VisitNumber = v.VisitNumber,
            PassNumber = v.PassNumber,
            GateId = v.GateId,
            GateName = v.Gate?.GateName ?? (!string.IsNullOrEmpty(v.GateName) ? v.GateName : "Main Gate 1 (HQ Entry)"),
            GateLocation = v.Gate?.Location ?? "South Perimeter Base Entrance",
            HostName = v.HostName,
            Purpose = v.Purpose,
            InTime = v.InTime,
            Status = v.Status.ToString(),
            EnteredBy = v.EnteredBy,
            VehicleNumber = v.VehicleNumber
        }).ToList();
    }
}
