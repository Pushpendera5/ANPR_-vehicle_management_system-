using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class Gate : BaseEntity
{
    public string GateNumber { get; set; } = string.Empty;
    public string GateName { get; set; } = string.Empty;
    public string GateType { get; set; } = "Combined"; // Vehicle, Pedestrian, Combined
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }

    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
