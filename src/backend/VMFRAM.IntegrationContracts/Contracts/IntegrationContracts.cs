namespace VMFRAM.IntegrationContracts.Contracts;

public static class IstTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(5.5);
    public static DateTimeOffset Now => DateTimeOffset.UtcNow.ToOffset(Offset);
}

public class ANPREventContract
{
    public string? SourceEventId { get; set; }
    public Guid? DeviceId { get; set; }
    public Guid? GateId { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string? Direction { get; set; } // "IN" or "OUT" (defaults to Camera Device's configured Direction)
    public double Confidence { get; set; } = 0.95;
    public DateTimeOffset CaptureTime { get; set; } = IstTime.Now;
    public string? CameraIp { get; set; }
    public string? PlateImageUrl { get; set; }
    public bool IsSimulated { get; set; } = false;
}

public class ANPRDecisionResultContract
{
    public Guid DecisionId { get; set; } = Guid.NewGuid();
    public string Decision { get; set; } = "Authorized"; // Authorized, Denied, ManualOverride
    public string Reason { get; set; } = string.Empty;
    public string? VehicleNumber { get; set; }
    public string Direction { get; set; } = "IN";
    public Guid? GateId { get; set; }
    public string? GateName { get; set; }
    public string? OwnerName { get; set; }
    public string? OwnerOrganisation { get; set; }
    public bool TriggerBarrier { get; set; } = false;
    public string? BarrierCommandId { get; set; }
    public DateTimeOffset EvaluatedAt { get; set; } = IstTime.Now;
}

public class FaceEventContract
{
    public string? SourceEventId { get; set; }
    public Guid? DeviceId { get; set; }
    public Guid? GateId { get; set; }
    public string ArmyNumber { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN"; // IN or OUT
    public double Confidence { get; set; } = 0.98;
    public DateTimeOffset CaptureTime { get; set; } = IstTime.Now;
    public bool IsSimulated { get; set; } = false;
}

public class FaceDecisionResultContract
{
    public Guid DecisionId { get; set; } = Guid.NewGuid();
    public string Decision { get; set; } = "Authorized";
    public string Reason { get; set; } = string.Empty;
    public string? ArmyNumber { get; set; }
    public string? EmployeeName { get; set; }
    public string? Rank { get; set; }
    public DateTimeOffset EvaluatedAt { get; set; } = IstTime.Now;
}

public class BarrierCommandContract
{
    public string CommandId { get; set; } = Guid.NewGuid().ToString("N");
    public Guid? DeviceId { get; set; }
    public Guid? GateId { get; set; }
    public string CommandType { get; set; } = "Open"; // Open, Close, KeepOpen, Lock
    public string TriggerSource { get; set; } = "ANPR_Match";
    public DateTimeOffset RequestedAt { get; set; } = IstTime.Now;
    public bool IsSimulated { get; set; } = false;
}

public class BarrierCommandResultContract
{
    public string CommandId { get; set; } = string.Empty;
    public bool Success { get; set; } = true;
    public string ExecutionStatus { get; set; } = "Executed";
    public string? OutcomeMessage { get; set; }
    public DateTimeOffset AcknowledgedAt { get; set; } = IstTime.Now;
}

public class AttendanceIngestionContract
{
    public string? SourceEventId { get; set; }
    public string ArmyNumber { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public Guid? DeviceId { get; set; }
    public string Direction { get; set; } = "IN";
    public DateTimeOffset EventTime { get; set; } = IstTime.Now;
    public double? ConfidenceScore { get; set; }
    public bool IsSimulated { get; set; } = false;
}

public class DeviceHeartbeatContract
{
    public Guid DeviceId { get; set; }
    public string DeviceCode { get; set; } = string.Empty;
    public string OnlineStatus { get; set; } = "Online";
    public int ResponseTimeMs { get; set; } = 12;
    public string? FirmwareVersion { get; set; }
    public DateTimeOffset Timestamp { get; set; } = IstTime.Now;
}
