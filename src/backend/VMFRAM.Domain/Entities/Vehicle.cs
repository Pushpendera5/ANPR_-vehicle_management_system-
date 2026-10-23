using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class Vehicle : BaseEntity
{
    public int SrNo { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string OriginalVehicleNumber { get; set; } = string.Empty;
    public string OwnerOrganisation { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = "Light Motor Vehicle";
    public VehicleStatus VehicleStatus { get; set; } = VehicleStatus.Active;
    public string? DeactivationReason { get; set; }
    public string? DeactivatedBy { get; set; }
    public DateTimeOffset? DeactivatedAt { get; set; }

    public ICollection<VehicleMovement> Movements { get; set; } = new List<VehicleMovement>();
}
