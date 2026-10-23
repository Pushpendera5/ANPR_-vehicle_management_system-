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
    Task<PagedResult<VehicleMovementDto>> GetVehicleMovementsAsync(
        Guid? vehicleId,
        string? search = null,
        DateTimeOffset? fromDate = null,
        DateTimeOffset? toDate = null,
        string? direction = null,
        Guid? gateId = null,
        int page = 1,
        int pageSize = 15);
    Task<VehicleMovementDto> RecordMovementAsync(CreateVehicleMovementDto dto, string username);
}
