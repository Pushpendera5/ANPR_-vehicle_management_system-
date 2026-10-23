namespace VMFRAM.Application.DTOs;

public class DashboardSummaryDto
{
    public int TotalRegisteredVehicles { get; set; }
    public int VehiclesCurrentlyInside { get; set; }
    public int VehiclesEnteredToday { get; set; }
    public int VehiclesExitedToday { get; set; }

    public int TotalRegisteredVisitors { get; set; }
    public int VisitorsCurrentlyInside { get; set; }
    public int PermissionsExpiringSoon { get; set; }
    public int PendingVisitorApprovals { get; set; }

    public int TotalRegisteredEmployees { get; set; }
    public int EmployeesPresentToday { get; set; }
    public int EmployeesLateToday { get; set; }
    public int EmployeesMissingOutToday { get; set; }

    public int AuthorizedAttemptsToday { get; set; }
    public int DeniedAttemptsToday { get; set; }

    public int OnlineDevicesCount { get; set; }
    public int TotalDevicesCount { get; set; }

    public List<GateActivitySummaryDto> GateActivity { get; set; } = new();
    public List<HourlyActivityDto> HourlyTrend { get; set; } = new();
    public List<LiveActivityFeedItemDto> RecentActivity { get; set; } = new();
}

public class GateActivitySummaryDto
{
    public string GateName { get; set; } = string.Empty;
    public int VehicleMovements { get; set; }
    public int VisitorMovements { get; set; }
    public int EmployeeCheckins { get; set; }
}

public class HourlyActivityDto
{
    public string Hour { get; set; } = string.Empty;
    public int Vehicles { get; set; }
    public int Visitors { get; set; }
    public int Employees { get; set; }
}

public class LiveActivityFeedItemDto
{
    public Guid Id { get; set; }
    public string Category { get; set; } = "Vehicle"; // Vehicle, Visitor, Employee, Device
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string GateName { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN";
    public string Status { get; set; } = "Authorized";
    public DateTimeOffset Timestamp { get; set; }
    public bool IsSimulated { get; set; }
}
