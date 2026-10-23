using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using VMFRAM.Api.Hubs;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/vehicles")]
[Authorize]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;
    private readonly IHubContext<DashboardHub> _hub;

    public VehiclesController(IVehicleService vehicleService, IHubContext<DashboardHub> hub)
    {
        _vehicleService = vehicleService;
        _hub = hub;
    }

    [HttpGet]
    public async Task<IActionResult> GetVehicles([FromQuery] string? search, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 15)
    {
        var result = await _vehicleService.GetVehiclesAsync(search, status, page, pageSize);
        return Ok(ApiResponse<PagedResult<VehicleDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetVehicleById(Guid id)
    {
        var result = await _vehicleService.GetVehicleByIdAsync(id);
        if (result == null) return NotFound(ApiResponse<string>.Fail("Vehicle not found."));
        return Ok(ApiResponse<VehicleDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> RegisterVehicle([FromBody] CreateVehicleDto dto)
    {
        var username = User.Identity?.Name ?? "operator";
        var result = await _vehicleService.RegisterVehicleAsync(dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("VehicleRegistered", result);
        return CreatedAtAction(nameof(GetVehicleById), new { id = result.Id }, ApiResponse<VehicleDto>.Ok(result, "Vehicle registered successfully."));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateVehicle(Guid id, [FromBody] UpdateVehicleDto dto)
    {
        var username = User.Identity?.Name ?? "operator";
        var result = await _vehicleService.UpdateVehicleAsync(id, dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("VehicleUpdated", result);
        return Ok(ApiResponse<VehicleDto>.Ok(result, "Vehicle updated successfully."));
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> ActivateVehicle(Guid id)
    {
        var username = User.Identity?.Name ?? "supervisor";
        var success = await _vehicleService.ActivateVehicleAsync(id, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Vehicle not found."));
        await _hub.Clients.Group("DashboardClients").SendAsync("VehicleStatusChanged", new { id, status = "Active" });
        return Ok(ApiResponse<string>.Ok("Vehicle activated successfully."));
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateVehicle(Guid id, [FromBody] DeactivateVehicleDto dto)
    {
        var username = User.Identity?.Name ?? "supervisor";
        var success = await _vehicleService.DeactivateVehicleAsync(id, dto, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Vehicle not found."));
        await _hub.Clients.Group("DashboardClients").SendAsync("VehicleStatusChanged", new { id, status = "Inactive", dto.Reason });
        return Ok(ApiResponse<string>.Ok("Vehicle deactivated successfully."));
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> ArchiveVehicle(Guid id)
    {
        var username = User.Identity?.Name ?? "supervisor";
        var success = await _vehicleService.ArchiveVehicleAsync(id, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Vehicle not found."));
        return Ok(ApiResponse<string>.Ok("Vehicle archived successfully."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteVehicle(Guid id)
    {
        var username = User.Identity?.Name ?? "supervisor";
        var success = await _vehicleService.ArchiveVehicleAsync(id, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Vehicle not found."));
        return Ok(ApiResponse<string>.Ok("Vehicle deleted successfully."));
    }

    [HttpGet("{id:guid}/movements")]
    public async Task<IActionResult> GetVehicleMovements(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 15)
    {
        var result = await _vehicleService.GetVehicleMovementsAsync(id, page: page, pageSize: pageSize);
        return Ok(ApiResponse<PagedResult<VehicleMovementDto>>.Ok(result));
    }

    [HttpGet("movements/all")]
    public async Task<IActionResult> GetAllMovements(
        [FromQuery] string? search,
        [FromQuery] DateTimeOffset? fromDate,
        [FromQuery] DateTimeOffset? toDate,
        [FromQuery] string? direction,
        [FromQuery] Guid? gateId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _vehicleService.GetVehicleMovementsAsync(null, search, fromDate, toDate, direction, gateId, page, pageSize);
        return Ok(ApiResponse<PagedResult<VehicleMovementDto>>.Ok(result));
    }

    [HttpPost("movements")]
    public async Task<IActionResult> RecordMovement([FromBody] CreateVehicleMovementDto dto)
    {
        var username = User.Identity?.Name ?? "gateop";
        var result = await _vehicleService.RecordMovementAsync(dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("VehicleMovementRecorded", result);
        return Ok(ApiResponse<VehicleMovementDto>.Ok(result, "Vehicle movement recorded."));
    }
}
