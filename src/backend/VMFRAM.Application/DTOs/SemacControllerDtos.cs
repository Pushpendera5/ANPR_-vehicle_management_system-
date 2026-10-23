namespace VMFRAM.Application.DTOs;

/// <summary>
/// DTOs for the SEMAC / Mivanta MAC-D1 Boom Barrier Controller.
/// Controller relay connects to the Boom Barrier, triggered by Camera ANPR vehicle recognition.
/// </summary>
public class SemacBarrierStatusDto
{
    public string ControllerName { get; set; } = "SEMAC Boom Barrier Controller";
    public string ModelName { get; set; } = "SEMAC / Mivanta MAC-D1";
    public string Role { get; set; } = "Boom Barrier Relay Controller (ANPR Camera Triggered)";
    public int ListenPort { get; set; } = 2000;
    public bool IsListening { get; set; }
    public int ConnectedControllersCount { get; set; }
    public DateTimeOffset ServerTime { get; set; }
}

public class SemacPulseBarrierDto
{
    public int TerminalId { get; set; } = 1;
    public int RelayIndex { get; set; } = 1;
    public string VehicleNumber { get; set; } = string.Empty;
    public string TriggerSource { get; set; } = "ANPR Camera Plate Recognition";
    public string? ControllerIp { get; set; }
    public int ControllerPort { get; set; } = 2000;
    public int? PulseDurationMs { get; set; }
}

public class SemacBarrierLogDto
{
    public string LogId { get; set; } = Guid.NewGuid().ToString();
    public DateTimeOffset Timestamp { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public int TerminalId { get; set; } = 1;
    public int RelayIndex { get; set; } = 1;
    public string Action { get; set; } = "Boom Barrier Open Pulse";
    public string Status { get; set; } = "Executed";
    public string Remarks { get; set; } = string.Empty;
}
