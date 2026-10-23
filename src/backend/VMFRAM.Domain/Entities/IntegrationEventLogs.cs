using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class ANPREvent : BaseEntity
{
    public string? SourceEventId { get; set; }
    public Guid? DeviceId { get; set; }
    public Device? Device { get; set; }
    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }

    public string PlateNumber { get; set; } = string.Empty;
    public string NormalizedPlate { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public DateTimeOffset CaptureTime { get; set; }
    public DateTimeOffset ReceiptTime { get; set; } = IstClock.Now;

    public AccessDecision Decision { get; set; }
    public string? DecisionReason { get; set; }
    public string? PlateImageUrl { get; set; }
    public bool IsSimulated { get; set; } = true;
}

public class FaceRecognitionEvent : BaseEntity
{
    public string? SourceEventId { get; set; }
    public Guid? DeviceId { get; set; }
    public Device? Device { get; set; }
    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }

    public string ArmyNumber { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public double Confidence { get; set; }
    public MovementDirection Direction { get; set; }
    public DateTimeOffset CaptureTime { get; set; }
    public DateTimeOffset ReceiptTime { get; set; } = IstClock.Now;

    public AccessDecision Decision { get; set; }
    public string? DecisionReason { get; set; }
    public bool IsSimulated { get; set; } = true;
}

public class BarrierCommandLog : BaseEntity
{
    public string CommandId { get; set; } = Guid.NewGuid().ToString("N");
    public Guid? DeviceId { get; set; }
    public Device? Device { get; set; }
    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }

    public BarrierCommandType CommandType { get; set; } = BarrierCommandType.Open;
    public string TriggerSource { get; set; } = "ANPR_Match";
    public DateTimeOffset RequestedAt { get; set; } = IstClock.Now;
    public DateTimeOffset? AcknowledgedAt { get; set; }
    public string ExecutionStatus { get; set; } = "Executed"; // Requested, Executed, Failed, Timeout
    public string? OutcomeMessage { get; set; }
    public bool IsSimulated { get; set; } = true;
}

public class AccessDecisionLog : BaseEntity
{
    public string SubjectType { get; set; } = "Vehicle"; // Vehicle, Visitor, Employee
    public string SubjectIdentifier { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string GateName { get; set; } = string.Empty;
    public MovementDirection Direction { get; set; }
    public AccessDecision Decision { get; set; }
    public string DecisionReason { get; set; } = string.Empty;
    public DateTimeOffset DecisionTime { get; set; } = IstClock.Now;
    public string EvaluatedBy { get; set; } = "PolicyEngine";
    public bool IsSimulated { get; set; } = false;
}

public class DeviceHealthLog : BaseEntity
{
    public Guid DeviceId { get; set; }
    public Device? Device { get; set; }
    public DeviceOnlineStatus Status { get; set; }
    public int ResponseTimeMs { get; set; }
    public string? DiagnosticMessage { get; set; }
    public DateTimeOffset CheckedAt { get; set; } = IstClock.Now;
}
