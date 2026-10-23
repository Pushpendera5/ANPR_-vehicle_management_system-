using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly VmframDbContext _db;
    private readonly IMemoryCache _cache;
    public const string DashboardCacheKey = "VMFRAM_Dashboard_Summary";

    public DashboardService(VmframDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        // 1. High-Speed In-Memory Cache Lookup (Sub-Millisecond 0-1ms response)
        if (_cache.TryGetValue(DashboardCacheKey, out DashboardSummaryDto? cached) && cached != null)
        {
            return cached;
        }

        var now = IstClock.Now;
        var today = IstClock.Today;
        var todayStart = IstClock.TodayStart;
        var todayEnd = todayStart.AddDays(1);

        // 2. Base registered vehicles are INSIDE by default (out first, then return in)
        var totalVehicles = await _db.Vehicles.AsNoTracking().CountAsync(v => !v.IsDeleted);
        var vehiclesEnteredToday = await _db.VehicleMovements.AsNoTracking()
            .CountAsync(m => m.MovementTime >= todayStart && m.Direction == MovementDirection.IN);
        var vehiclesExitedToday = await _db.VehicleMovements.AsNoTracking()
            .CountAsync(m => m.MovementTime >= todayStart && m.Direction == MovementDirection.OUT);

        // Vehicle is OUTSIDE only if its latest recorded movement was OUT
        var latestMovements = await _db.VehicleMovements
            .AsNoTracking()
            .Where(m => m.VehicleId != null && m.Decision == AccessDecision.Authorized)
            .GroupBy(m => m.VehicleId)
            .Select(g => g.OrderByDescending(x => x.MovementTime).First())
            .ToListAsync();
        var vehiclesCurrentlyOut = latestMovements.Count(m => m.Direction == MovementDirection.OUT);
        var vehiclesCurrentlyInside = Math.Max(0, totalVehicles - vehiclesCurrentlyOut);

        // 3. Visitors
        var totalVisitors = await _db.Visitors.AsNoTracking().CountAsync();
        var visitorsCurrentlyInside = await _db.VisitorVisits.AsNoTracking()
            .CountAsync(v => v.Status == VisitorVisitStatus.Inside);
        var permissionsExpiringSoon = await _db.Visitors.AsNoTracking()
            .CountAsync(v => v.PermissionValidUntil >= now && v.PermissionValidUntil <= now.AddHours(24));
        var pendingVisitorApprovals = await _db.Visitors.AsNoTracking()
            .CountAsync(v => v.AuthorizationStatus == VisitorAuthorizationStatus.Pending);

        // 4. Employees & Attendance
        var totalEmployees = await _db.Employees.AsNoTracking().CountAsync();
        var todaySessions = await _db.AttendanceSessions.AsNoTracking().Where(s => s.Date == today).ToListAsync();
        var employeesPresentToday = todaySessions.Count(s => s.FirstInTime != null);
        var employeesLateToday = todaySessions.Count(s => s.IsLate);
        var employeesMissingOutToday = todaySessions.Count(s => s.IsMissingOut);

        // 5. Access Attempts & Devices
        var authorizedAttempts = await _db.VehicleMovements.AsNoTracking()
            .CountAsync(m => m.MovementTime >= todayStart && m.Decision == AccessDecision.Authorized);
        var deniedAttempts = await _db.VehicleMovements.AsNoTracking()
            .CountAsync(m => m.MovementTime >= todayStart && m.Decision == AccessDecision.Denied);

        var totalDevices = await _db.Devices.AsNoTracking().CountAsync();
        var onlineDevices = await _db.Devices.AsNoTracking()
            .CountAsync(d => d.OnlineStatus == DeviceOnlineStatus.Online);

        // 6. Fast Aggregated Gate Activity (Single Group-By Queries instead of 30 roundtrips)
        var gates = await _db.Gates.AsNoTracking().OrderBy(g => g.GateNumber).ToListAsync();

        var vmByGate = await _db.VehicleMovements.AsNoTracking()
            .Where(m => m.GateId != null && m.MovementTime >= todayStart)
            .GroupBy(m => m.GateId!.Value)
            .Select(g => new { GateId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.GateId, x => x.Count);

        var vvByGate = await _db.VisitorVisits.AsNoTracking()
            .Where(v => v.GateId != null && v.InTime >= todayStart)
            .GroupBy(v => v.GateId!.Value)
            .Select(g => new { GateId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.GateId, x => x.Count);

        var aeByGate = await _db.AttendanceEvents.AsNoTracking()
            .Where(a => a.GateId != null && a.EventTime >= todayStart)
            .GroupBy(a => a.GateId!.Value)
            .Select(g => new { GateId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.GateId, x => x.Count);

        var gateSummaries = gates.Select(g => new GateActivitySummaryDto
        {
            GateName = g.GateName,
            VehicleMovements = vmByGate.TryGetValue(g.Id, out var vm) ? vm : 0,
            VisitorMovements = vvByGate.TryGetValue(g.Id, out var vv) ? vv : 0,
            EmployeeCheckins = aeByGate.TryGetValue(g.Id, out var ae) ? ae : 0
        }).ToList();

        // 7. Fast Hourly Trend (In-memory binning from 3 lightweight indexed hour lists)
        var vmHours = await _db.VehicleMovements.AsNoTracking()
            .Where(m => m.MovementTime >= todayStart && m.MovementTime < todayEnd)
            .Select(m => m.MovementTime.Hour)
            .ToListAsync();

        var vvHours = await _db.VisitorVisits.AsNoTracking()
            .Where(v => v.InTime >= todayStart && v.InTime < todayEnd)
            .Select(v => v.InTime.Hour)
            .ToListAsync();

        var aeHours = await _db.AttendanceEvents.AsNoTracking()
            .Where(a => a.EventTime >= todayStart && a.EventTime < todayEnd)
            .Select(a => a.EventTime.Hour)
            .ToListAsync();

        var hourlyTrend = new List<HourlyActivityDto>();
        for (int h = 6; h <= 20; h += 2)
        {
            int nextH = h + 2;
            hourlyTrend.Add(new HourlyActivityDto
            {
                Hour = $"{h:D2}:00",
                Vehicles = vmHours.Count(hr => hr >= h && hr < nextH),
                Visitors = vvHours.Count(hr => hr >= h && hr < nextH),
                Employees = aeHours.Count(hr => hr >= h && hr < nextH)
            });
        }

        // 8. Recent Activity Feed
        var recentMovements = await _db.VehicleMovements.AsNoTracking()
            .OrderByDescending(m => m.MovementTime)
            .Take(10)
            .ToListAsync();

        var recentVisits = await _db.VisitorVisits.AsNoTracking()
            .Include(v => v.Visitor)
            .OrderByDescending(v => v.InTime)
            .Take(10)
            .ToListAsync();

        var feed = new List<LiveActivityFeedItemDto>();

        foreach (var m in recentMovements)
        {
            feed.Add(new LiveActivityFeedItemDto
            {
                Id = m.Id,
                Category = "Vehicle",
                Title = $"Vehicle {m.VehicleNumber}",
                Subtitle = m.DriverName != null ? $"Driver: {m.DriverName}" : m.DecisionReason ?? "Movement recorded",
                GateName = m.GateName,
                Direction = m.Direction.ToString(),
                Status = m.Decision.ToString(),
                Timestamp = m.MovementTime,
                IsSimulated = m.IsSimulated
            });
        }

        foreach (var v in recentVisits)
        {
            feed.Add(new LiveActivityFeedItemDto
            {
                Id = v.Id,
                Category = "Visitor",
                Title = $"Visitor: {v.Visitor?.Name ?? "Visitor"}",
                Subtitle = $"Host: {v.HostName} | Pass: {v.PassNumber}",
                GateName = v.GateName,
                Direction = v.Status == VisitorVisitStatus.Inside ? "IN" : "OUT",
                Status = v.Status.ToString(),
                Timestamp = v.InTime,
                IsSimulated = false
            });
        }

        feed = feed.OrderByDescending(f => f.Timestamp).Take(15).ToList();

        var summary = new DashboardSummaryDto
        {
            TotalRegisteredVehicles = totalVehicles,
            VehiclesCurrentlyInside = vehiclesCurrentlyInside,
            VehiclesEnteredToday = vehiclesEnteredToday,
            VehiclesExitedToday = vehiclesExitedToday,
            TotalRegisteredVisitors = totalVisitors,
            VisitorsCurrentlyInside = visitorsCurrentlyInside,
            PermissionsExpiringSoon = permissionsExpiringSoon,
            PendingVisitorApprovals = pendingVisitorApprovals,
            TotalRegisteredEmployees = totalEmployees,
            EmployeesPresentToday = employeesPresentToday,
            EmployeesLateToday = employeesLateToday,
            EmployeesMissingOutToday = employeesMissingOutToday,
            AuthorizedAttemptsToday = authorizedAttempts,
            DeniedAttemptsToday = deniedAttempts,
            OnlineDevicesCount = onlineDevices,
            TotalDevicesCount = totalDevices,
            GateActivity = gateSummaries,
            HourlyTrend = hourlyTrend,
            RecentActivity = feed
        };

        // Cache summary in RAM for 2.5 seconds (ultra fast sub-millisecond polling)
        _cache.Set(DashboardCacheKey, summary, TimeSpan.FromSeconds(2.5));

        return summary;
    }
}
