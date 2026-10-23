using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class Lane : BaseEntity
{
    public string LaneName { get; set; } = string.Empty; // "Lane 1", "Lane 2"
    public string Direction { get; set; } = "IN"; // "IN", "OUT"
    public string Location { get; set; } = string.Empty; // "Main Gate", "HQ South Gate"

    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }

    // Camera Configuration (ANPR Camera)
    public string CameraIp { get; set; } = "192.168.1.101";
    public int CameraPort { get; set; } = 8000;
    public string? CameraUsername { get; set; } = "admin";
    public string? CameraPassword { get; set; }

    // Merged Boom Barrier Controller Configuration
    public string ControllerIp { get; set; } = "192.168.1.110";
    public int ControllerPort { get; set; } = 2000;
    public string RelayChannel { get; set; } = "Relay 1";
    public int PulseDurationMs { get; set; } = 1500;

    public string OnlineStatus { get; set; } = "Online";
    public bool IsActive { get; set; } = true;
}
