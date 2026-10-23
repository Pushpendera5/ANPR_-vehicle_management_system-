using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class SystemSetting : BaseEntity
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Group { get; set; } = "General"; // General, Security, Attendance, Device
    public bool IsEncrypted { get; set; } = false;
}
