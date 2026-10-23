using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;

namespace VMFRAM.Application.Interfaces;

public interface IVehicleService
{
    Task<PagedResult<VehicleDto>> GetVehiclesAsync(string? search, string? status, int page, int pageSize);
    Task<VehicleDto?> GetVehicleByIdAsync(Guid id);
    Task<VehicleDto?> GetVehicleByNumberAsync(string vehicleNumber);
    Task<VehicleDto> RegisterVehicleAsync(CreateVehicleDto dto, string username);
    Task<VehicleDto> UpdateVehicleAsync(Guid id, UpdateVehicleDto dto, string username);
    Task<bool> ActivateVehicleAsync(Guid id, string username);
    Task<bool> DeactivateVehicleAsync(Guid id, DeactivateVehicleDto dto, string username);
    Task<bool> ArchiveVehicleAsync(Guid id, string username);
    Task<PagedResult<VehicleMovementDto>> GetVehicleMovementsAsync(Guid? vehicleId, int page, int pageSize);
    Task<VehicleMovementDto> RecordMovementAsync(CreateVehicleMovementDto dto, string username);
}
