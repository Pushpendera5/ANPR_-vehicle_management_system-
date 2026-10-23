using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class VehicleMovement : BaseEntity
{
    public Guid? VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public string VehicleNumber { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }
    public string GateName { get; set; } = string.Empty;

    public MovementDirection Direction { get; set; }
    public DateTimeOffset MovementTime { get; set; } = IstClock.Now;
    public string? DriverName { get; set; }
    public string? DriverMobile { get; set; }

    public AccessDecision Decision { get; set; } = AccessDecision.Authorized;
    public string? DecisionReason { get; set; }
    public string BarrierStatus { get; set; } = "Closed";
    public string? CameraEventId { get; set; }
    public double? ConfidenceScore { get; set; }
    public string? PlateImageUrl { get; set; }
    public bool IsSimulated { get; set; } = false;
    public string RecordedBy { get; set; } = "System";
}
