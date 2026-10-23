using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class AttendanceCorrection : BaseEntity
{
    public Guid AttendanceSessionId { get; set; }
    public AttendanceSession? AttendanceSession { get; set; }

    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public DateTimeOffset? OldInTime { get; set; }
    public DateTimeOffset? NewInTime { get; set; }

    public DateTimeOffset? OldOutTime { get; set; }
    public DateTimeOffset? NewOutTime { get; set; }

    public string Reason { get; set; } = string.Empty;
    public string CorrectedBy { get; set; } = string.Empty;
    public DateTimeOffset CorrectedAt { get; set; } = IstClock.Now;
    public string? ApprovedBy { get; set; }
}
