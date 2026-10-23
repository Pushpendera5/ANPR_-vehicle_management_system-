using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class AttendanceEvent : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public string ArmyNumber { get; set; } = string.Empty;

    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }

    public Guid? DeviceId { get; set; }
    public Device? Device { get; set; }

    public MovementDirection Direction { get; set; }
    public DateTimeOffset EventTime { get; set; } = IstClock.Now;
    public DateTimeOffset ReceiptTime { get; set; } = IstClock.Now;

    public string? SourceEventId { get; set; }
    public double? ConfidenceScore { get; set; }
    public bool IsSimulated { get; set; } = false;
    public bool IsProcessed { get; set; } = false;
}
