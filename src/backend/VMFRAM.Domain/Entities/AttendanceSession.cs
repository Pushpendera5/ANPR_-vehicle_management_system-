using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class AttendanceSession : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public string ArmyNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    public Guid? ShiftId { get; set; }
    public Shift? Shift { get; set; }

    public DateTimeOffset? FirstInTime { get; set; }
    public DateTimeOffset? LastOutTime { get; set; }
    public double TotalHoursWorked { get; set; } = 0.0;

    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    public bool IsLate { get; set; } = false;
    public bool IsEarlyDeparture { get; set; } = false;
    public bool IsMissingOut { get; set; } = false;

    public bool IsCorrected { get; set; } = false;
    public string? CorrectionReason { get; set; }

    public ICollection<AttendanceCorrection> Corrections { get; set; } = new List<AttendanceCorrection>();
}
