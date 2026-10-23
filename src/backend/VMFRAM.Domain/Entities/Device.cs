using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class Device : BaseEntity
{
    public string DeviceCode { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public DeviceType DeviceType { get; set; }
    public string IpAddress { get; set; } = "192.168.1.100";
    public int Port { get; set; } = 8000;
    public string? MacAddress { get; set; }
    public string Location { get; set; } = string.Empty;

    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }

    public string VendorModel { get; set; } = string.Empty;
    public string? FirmwareVersion { get; set; }
    public string Direction { get; set; } = "IN"; // "IN", "OUT", "Both"
    public string? RelayChannel { get; set; } = "Relay 1";
    public int PulseDurationMs { get; set; } = 1500;
    public string CommunicationProtocol { get; set; } = "TCP/IP"; // "TCP/IP", "Modbus TCP", "HTTP REST", "RS485"
    public string? RtspUrl { get; set; }
    public string? ChannelId { get; set; }
    public string ConfiguredStatus { get; set; } = "Active"; // Active, Inactive, Maintenance
    public DeviceOnlineStatus OnlineStatus { get; set; } = DeviceOnlineStatus.Online;
    public DateTimeOffset? LastSeenAt { get; set; }
    public string SyncStatus { get; set; } = "Synced"; // Synced, Pending, Failed
    public string? LastError { get; set; }
    public bool IsSimulated { get; set; } = true;
}
