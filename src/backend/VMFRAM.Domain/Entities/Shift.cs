using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class Shift : BaseEntity
{
    public string ShiftName { get; set; } = "General Shift";
    public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0);
    public TimeSpan EndTime { get; set; } = new TimeSpan(17, 30, 0);
    public int GracePeriodMinutes { get; set; } = 15;
    public int LateThresholdMinutes { get; set; } = 30;
    public int EarlyDepartureMinutes { get; set; } = 30;
    public bool IsOvernight { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}
