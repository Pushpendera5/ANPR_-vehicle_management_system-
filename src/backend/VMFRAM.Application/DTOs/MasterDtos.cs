namespace VMFRAM.Application.DTOs;

public class GateDto
{
    public Guid Id { get; set; }
    public string GateNumber { get; set; } = string.Empty;
    public string GateName { get; set; } = string.Empty;
    public string GateType { get; set; } = "Combined";
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

public class CreateGateDto
{
    public string GateNumber { get; set; } = string.Empty;
    public string GateName { get; set; } = string.Empty;
    public string GateType { get; set; } = "Combined";
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateGateDto
{
    public string GateNumber { get; set; } = string.Empty;
    public string GateName { get; set; } = string.Empty;
    public string GateType { get; set; } = "Combined";
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class LaneDto
{
    public Guid Id { get; set; }
    public string LaneName { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN";
    public string Location { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string? GateName { get; set; }

    // Camera Configuration
    public string CameraIp { get; set; } = string.Empty;
    public int CameraPort { get; set; } = 8000;
    public string? CameraUsername { get; set; } = "admin";
    public string? CameraPassword { get; set; }

    // Merged Boom Barrier Controller Configuration
    public string ControllerIp { get; set; } = string.Empty;
    public int ControllerPort { get; set; } = 2000;
    public string RelayChannel { get; set; } = "Relay 1";
    public int PulseDurationMs { get; set; } = 1500;

    public string OnlineStatus { get; set; } = "Online";
    public bool IsActive { get; set; } = true;
}

public class CreateLaneDto
{
    public string LaneName { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN";
    public string Location { get; set; } = string.Empty;
    public Guid? GateId { get; set; }

    // Camera Details
    public string CameraIp { get; set; } = string.Empty;
    public int CameraPort { get; set; } = 8000;
    public string? CameraUsername { get; set; } = "admin";
    public string? CameraPassword { get; set; }

    // Merged Controller Details
    public string ControllerIp { get; set; } = string.Empty;
    public int ControllerPort { get; set; } = 2000;
    public string RelayChannel { get; set; } = "Relay 1";
    public int PulseDurationMs { get; set; } = 1500;
}

public class UpdateLaneDto : CreateLaneDto
{
}

public class GateHardwareConfigDto
{
    public Guid GateId { get; set; }
    
    // Boom Barrier Controller (Relay Trigger)
    public string ControllerIp { get; set; } = string.Empty;
    public int ControllerPort { get; set; } = 2000;
    public string ControllerRelay { get; set; } = "Relay 1";
    
    // ANPR Camera 1 (Lane 1 IN)
    public string Camera1Ip { get; set; } = string.Empty;
    public int Camera1Port { get; set; } = 8000;
    
    // ANPR Camera 2 (Lane 1 OUT)
    public string Camera2Ip { get; set; } = string.Empty;
    public int Camera2Port { get; set; } = 8000;
    
    // ANPR Camera 3 (Lane 2 IN - Optional)
    public string? Camera3Ip { get; set; }
    public int Camera3Port { get; set; } = 8000;
    
    // ANPR Camera 4 (Lane 2 OUT - Optional)
    public string? Camera4Ip { get; set; }
    public int Camera4Port { get; set; } = 8000;
    
    // Face Recognition Machine (Personnel / Turnstile)
    public string? FaceMachineIp { get; set; }
    public int FaceMachinePort { get; set; } = 7788;
}

public class DepartmentDto
{
    public Guid Id { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string? HeadOfUnit { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateDepartmentDto
{
    public string UnitCode { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string? HeadOfUnit { get; set; }
    public string? ContactNumber { get; set; }
}

public class UpdateDepartmentDto
{
    public string UnitCode { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string? HeadOfUnit { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DeviceDto
{
    public Guid Id { get; set; }
    public string DeviceCode { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceType { get; set; } = "ANPRCamera"; // ANPRCamera, FaceTerminal, BoomBarrierController
    public string IpAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Location { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string? GateName { get; set; }
    public string VendorModel { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN"; // IN, OUT, Both
    public string? RelayChannel { get; set; } = "Relay 1";
    public int PulseDurationMs { get; set; } = 1500;
    public string CommunicationProtocol { get; set; } = "TCP/IP";
    public string? RtspUrl { get; set; }
    public string? ChannelId { get; set; }
    public string ConfiguredStatus { get; set; } = "Active";
    public string OnlineStatus { get; set; } = "Online";
    public DateTimeOffset? LastSeenAt { get; set; }
    public string SyncStatus { get; set; } = "Synced";
    public string? LastError { get; set; }
    public bool IsSimulated { get; set; } = true;
}

public class CreateDeviceDto
{
    public string DeviceCode { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceType { get; set; } = "ANPRCamera";
    public string IpAddress { get; set; } = "192.168.1.100";
    public int Port { get; set; } = 8000;
    public string Location { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string VendorModel { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN";
    public string? RelayChannel { get; set; } = "Relay 1";
    public int PulseDurationMs { get; set; } = 1500;
    public string CommunicationProtocol { get; set; } = "TCP/IP";
    public string? RtspUrl { get; set; }
    public string? ChannelId { get; set; }
    public bool IsSimulated { get; set; } = true;
}

public class UpdateDeviceDto
{
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceType { get; set; } = "BoomBarrierController";
    public string IpAddress { get; set; } = "192.168.1.100";
    public int Port { get; set; } = 8000;
    public string Location { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string VendorModel { get; set; } = string.Empty;
    public string Direction { get; set; } = "IN";
    public string? RelayChannel { get; set; } = "Relay 1";
    public int PulseDurationMs { get; set; } = 1500;
    public string CommunicationProtocol { get; set; } = "TCP/IP";
    public string? RtspUrl { get; set; }
    public string? ChannelId { get; set; }
    public string ConfiguredStatus { get; set; } = "Active";
    public bool IsSimulated { get; set; } = true;
}

public class ShiftDto
{
    public Guid Id { get; set; }
    public string ShiftName { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int GracePeriodMinutes { get; set; }
    public int LateThresholdMinutes { get; set; }
    public int EarlyDepartureMinutes { get; set; }
    public bool IsOvernight { get; set; }
    public bool IsActive { get; set; }
}

public class SystemSettingDto
{
    public Guid Id { get; set; }
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Group { get; set; } = "General";
}

public class RankDto
{
    public Guid Id { get; set; }
    public string RankCode { get; set; } = string.Empty;
    public string RankName { get; set; } = string.Empty;
    public string Category { get; set; } = "Officers";
    public int SeniorityOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

public class CreateRankDto
{
    public string RankCode { get; set; } = string.Empty;
    public string RankName { get; set; } = string.Empty;
    public string Category { get; set; } = "Officers";
    public int SeniorityOrder { get; set; } = 1;
    public string? Description { get; set; }
}

public class UpdateRankDto
{
    public string RankCode { get; set; } = string.Empty;
    public string RankName { get; set; } = string.Empty;
    public string Category { get; set; } = "Officers";
    public int SeniorityOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

public class AppointmentDto
{
    public Guid Id { get; set; }
    public string AppointmentCode { get; set; } = string.Empty;
    public string AppointmentName { get; set; } = string.Empty;
    public string Category { get; set; } = "Command";
    public int SeniorityLevel { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

public class CreateAppointmentDto
{
    public string AppointmentCode { get; set; } = string.Empty;
    public string AppointmentName { get; set; } = string.Empty;
    public string Category { get; set; } = "Command";
    public int SeniorityLevel { get; set; } = 1;
    public string? Description { get; set; }
}

public class UpdateAppointmentDto
{
    public string AppointmentCode { get; set; } = string.Empty;
    public string AppointmentName { get; set; } = string.Empty;
    public string Category { get; set; } = "Command";
    public int SeniorityLevel { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

public class VisitPurposeDto
{
    public Guid Id { get; set; }
    public string PurposeCode { get; set; } = string.Empty;
    public string PurposeName { get; set; } = string.Empty;
    public string Category { get; set; } = "Official";
    public bool RequiresEscort { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

public class CreateVisitPurposeDto
{
    public string PurposeCode { get; set; } = string.Empty;
    public string PurposeName { get; set; } = string.Empty;
    public string Category { get; set; } = "Official";
    public bool RequiresEscort { get; set; } = false;
    public string? Description { get; set; }
}

public class UpdateVisitPurposeDto
{
    public string PurposeCode { get; set; } = string.Empty;
    public string PurposeName { get; set; } = string.Empty;
    public string Category { get; set; } = "Official";
    public bool RequiresEscort { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}

