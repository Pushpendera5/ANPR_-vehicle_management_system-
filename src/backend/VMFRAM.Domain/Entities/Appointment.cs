using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class Appointment : BaseEntity
{
    public string AppointmentCode { get; set; } = string.Empty;
    public string AppointmentName { get; set; } = string.Empty;
    public string Category { get; set; } = "Command"; // Command, Administrative, Security, Technical, Staff
    public int SeniorityLevel { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}
