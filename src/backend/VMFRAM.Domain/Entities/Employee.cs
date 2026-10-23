using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class Employee : BaseEntity
{
    public int SrNo { get; set; }
    public string ArmyNumber { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UnitBranch { get; set; } = string.Empty;
    public string Appointment { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;

    public EmployeeAuthorizationStatus AuthorizationStatus { get; set; } = EmployeeAuthorizationStatus.Authorized;
    public string EmployeeStatus { get; set; } = "Active";

    public string? FaceEnrollmentReference { get; set; }
    public FaceEnrollmentStatus FaceEnrollmentStatus { get; set; } = FaceEnrollmentStatus.NotEnrolled;
    public DateTimeOffset? FaceSyncAt { get; set; }

    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Guid? ShiftId { get; set; }
    public Shift? Shift { get; set; }

    public string? DeactivationReason { get; set; }
    public string? DeactivatedBy { get; set; }
    public DateTimeOffset? DeactivatedAt { get; set; }

    public ICollection<AttendanceEvent> AttendanceEvents { get; set; } = new List<AttendanceEvent>();
    public ICollection<AttendanceSession> AttendanceSessions { get; set; } = new List<AttendanceSession>();
}
