namespace VMFRAM.Application.DTOs;

public class EmployeeDto
{
    public Guid Id { get; set; }
    public int SrNo { get; set; }
    public string ArmyNumber { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UnitBranch { get; set; } = string.Empty;
    public string Appointment { get; set; } = string.Empty;
    public DateTimeOffset? InTime { get; set; } // Derived from today's attendance
    public DateTimeOffset? OutTime { get; set; } // Derived from today's attendance
    public string MobileNumber { get; set; } = string.Empty;
    public string AuthorizationStatus { get; set; } = "Authorized"; // Authorized, Unauthorized
    public string EmployeeStatus { get; set; } = "Active";
    public string? FaceEnrollmentReference { get; set; }
    public string FaceEnrollmentStatus { get; set; } = "NotEnrolled"; // NotEnrolled, Enrolled, SyncPending, SyncFailed
    public DateTimeOffset? FaceSyncAt { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public Guid? ShiftId { get; set; }
    public string? ShiftName { get; set; }
    public string? DeactivationReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateEmployeeDto
{
    public string ArmyNumber { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UnitBranch { get; set; } = string.Empty;
    public string Appointment { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? FaceEnrollmentReference { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? ShiftId { get; set; }
}

public class UpdateEmployeeDto
{
    public string ArmyNumber { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UnitBranch { get; set; } = string.Empty;
    public string Appointment { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? FaceEnrollmentReference { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? ShiftId { get; set; }
}

public class AttendanceSessionDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string ArmyNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public string UnitBranch { get; set; } = string.Empty;
    public string? Appointment { get; set; }
    public DateTime Date { get; set; }
    public string? ShiftName { get; set; }
    public DateTimeOffset? FirstInTime { get; set; }
    public DateTimeOffset? LastOutTime { get; set; }
    public double TotalHoursWorked { get; set; }
    public string Status { get; set; } = "Present";
    public bool IsLate { get; set; }
    public bool IsEarlyDeparture { get; set; }
    public bool IsMissingOut { get; set; }
    public bool IsCorrected { get; set; }
    public string? CorrectionReason { get; set; }
}

public class AttendanceEventDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string ArmyNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN";
    public DateTimeOffset EventTime { get; set; }
    public string? GateName { get; set; }
    public string? GateLocation { get; set; }
    public string? DeviceCode { get; set; }
    public double? ConfidenceScore { get; set; }
    public bool IsSimulated { get; set; }
}

public class AttendanceCorrectionRequestDto
{
    public Guid AttendanceSessionId { get; set; }
    public DateTimeOffset? NewInTime { get; set; }
    public DateTimeOffset? NewOutTime { get; set; }
    public string Reason { get; set; } = string.Empty;
}
