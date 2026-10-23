using VMFRAM.Domain.Enums;

namespace VMFRAM.Application.DTOs;

public class VehicleDto
{
    public Guid Id { get; set; }
    public int SrNo { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string OriginalVehicleNumber { get; set; } = string.Empty;
    public string OwnerOrganisation { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string VehicleStatus { get; set; } = "Active"; // Active, Inactive
    public DateTimeOffset? InTime { get; set; } // Derived from latest movement
    public DateTimeOffset? OutTime { get; set; } // Derived from latest movement
    public bool IsInside { get; set; }
    public string? DeactivationReason { get; set; }
    public string? DeactivatedBy { get; set; }
    public DateTimeOffset? DeactivatedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateVehicleDto
{
    public string VehicleNumber { get; set; } = string.Empty;
    public string OwnerOrganisation { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = "Light Motor Vehicle";
}

public class UpdateVehicleDto
{
    public string VehicleNumber { get; set; } = string.Empty;
    public string OwnerOrganisation { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = "Light Motor Vehicle";
}

public class DeactivateVehicleDto
{
    public string Reason { get; set; } = string.Empty;
}

public class VehicleMovementDto
{
    public Guid Id { get; set; }
    public Guid? VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string GateName { get; set; } = string.Empty;
    public string? GateLocation { get; set; }
    public string Direction { get; set; } = "IN";
    public DateTimeOffset MovementTime { get; set; }
    public string? DriverName { get; set; }
    public string? DriverMobile { get; set; }
    public string Decision { get; set; } = "Authorized";
    public string? DecisionReason { get; set; }
    public string BarrierStatus { get; set; } = "Closed";
    public double? ConfidenceScore { get; set; }
    public string? PlateImageUrl { get; set; }
    public bool IsSimulated { get; set; }
    public string RecordedBy { get; set; } = string.Empty;
    public string? OwnerName { get; set; }
    public string? OwnerOrganisation { get; set; }
    public string? VehicleType { get; set; }
}

public class CreateVehicleMovementDto
{
    public string VehicleNumber { get; set; } = string.Empty;
    public Guid? GateId { get; set; }
    public string Direction { get; set; } = "IN"; // IN or OUT
    public string? DriverName { get; set; }
    public string? DriverMobile { get; set; }
    public string? OverrideReason { get; set; }
    public bool IsManualOverride { get; set; } = false;
    public bool IsSimulated { get; set; } = false;
}
