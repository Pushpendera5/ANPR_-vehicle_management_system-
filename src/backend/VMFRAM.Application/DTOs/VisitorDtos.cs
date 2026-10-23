namespace VMFRAM.Application.DTOs;

public class VisitorDto
{
    public Guid Id { get; set; }
    public int SrNo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string IdType { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string MeetingWithWhom { get; set; } = string.Empty;
    public string? HostDepartment { get; set; }
    public DateTimeOffset? InTime { get; set; } // Derived from latest/active visit
    public DateTimeOffset? OutTime { get; set; } // Derived from latest visit
    public string AuthorizationStatus { get; set; } = "Pending"; // Authorized, Unauthorized, Pending, Rejected, Expired
    public DateTimeOffset PermissionValidFrom { get; set; }
    public DateTimeOffset PermissionValidUntil { get; set; }
    public string VisitorStatus { get; set; } = "Active";
    public bool IsCurrentlyInside { get; set; }
    public bool IsExpiringSoon { get; set; } // e.g. within 24 hours
    public bool IsExpired { get; set; }
    public string? PhotoUrl { get; set; }
    public string? FaceEnrollmentReference { get; set; }
    public string? Remarks { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateVisitorDto
{
    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string IdType { get; set; } = "Aadhaar Card";
    public string MobileNumber { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string MeetingWithWhom { get; set; } = string.Empty;
    public string? HostDepartment { get; set; }
    public int? PresetDurationDays { get; set; } // 4 for 4-days, 5 for 5-days, null for custom
    public DateTimeOffset? PermissionValidFrom { get; set; }
    public DateTimeOffset? PermissionValidUntil { get; set; }
    public string? FaceEnrollmentReference { get; set; }
    public string? Remarks { get; set; }
    public bool AutoAuthorize { get; set; } = false; // By default pending approval unless supervisor registers
}

public class UpdateVisitorDto
{
    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string IdType { get; set; } = "Aadhaar Card";
    public string MobileNumber { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string MeetingWithWhom { get; set; } = string.Empty;
    public string? HostDepartment { get; set; }
    public DateTimeOffset PermissionValidFrom { get; set; }
    public DateTimeOffset PermissionValidUntil { get; set; }
    public string? FaceEnrollmentReference { get; set; }
    public string? Remarks { get; set; }
}

public class VisitorApprovalActionDto
{
    public bool Approved { get; set; }
    public string? Comments { get; set; }
    public string ApproverName { get; set; } = "Security Officer";
}

public class VisitorVisitDto
{
    public Guid Id { get; set; }
    public Guid VisitorId { get; set; }
    public string VisitorName { get; set; } = string.Empty;
    public string VisitorIdNumber { get; set; } = string.Empty;
    public string VisitNumber { get; set; } = string.Empty;
    public string PassNumber { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string GateName { get; set; } = string.Empty;
    public string? GateLocation { get; set; }
    public string HostName { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public DateTimeOffset InTime { get; set; }
    public DateTimeOffset? OutTime { get; set; }
    public string Status { get; set; } = "Inside"; // Inside, Completed, Overstayed
    public string EnteredBy { get; set; } = string.Empty;
    public string? ExitedBy { get; set; }
    public string? VehicleNumber { get; set; }
    public string? Remarks { get; set; }
    public string? IdType { get; set; }
    public string? MobileNumber { get; set; }
    public string? HostDepartment { get; set; }
}

public class CheckInVisitorDto
{
    public Guid VisitorId { get; set; }
    public Guid? GateId { get; set; }
    public string? PassNumber { get; set; }
    public string? VehicleNumber { get; set; }
    public string? Remarks { get; set; }
}

public class CheckOutVisitorDto
{
    public Guid? GateId { get; set; }
    public string? Remarks { get; set; }
}
