using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/masters")]
[Authorize]
public class MastersController : ControllerBase
{
    private readonly IMasterService _masterService;

    public MastersController(IMasterService masterService)
    {
        _masterService = masterService;
    }

    [HttpGet("gates")]
    public async Task<IActionResult> GetGates()
    {
        var result = await _masterService.GetGatesAsync();
        return Ok(ApiResponse<List<GateDto>>.Ok(result));
    }

    [HttpPost("gates")]
    public async Task<IActionResult> CreateGate([FromBody] CreateGateDto dto)
    {
        var result = await _masterService.CreateGateAsync(dto);
        return Ok(ApiResponse<GateDto>.Ok(result, "Gate created successfully."));
    }

    [HttpPut("gates/{id:guid}")]
    public async Task<IActionResult> UpdateGate(Guid id, [FromBody] UpdateGateDto dto)
    {
        var result = await _masterService.UpdateGateAsync(id, dto);
        return Ok(ApiResponse<GateDto>.Ok(result, "Gate updated successfully."));
    }

    [HttpDelete("gates/{id:guid}")]
    public async Task<IActionResult> DeleteGate(Guid id)
    {
        var result = await _masterService.DeleteGateAsync(id);
        return Ok(ApiResponse<bool>.Ok(result, "Gate deleted successfully."));
    }

    [HttpPost("gates/configure-hardware")]
    public async Task<IActionResult> ConfigureGateHardware([FromBody] GateHardwareConfigDto dto)
    {
        var result = await _masterService.ConfigureGateHardwareAsync(dto);
        return Ok(ApiResponse<List<DeviceDto>>.Ok(result, "Gate hardware and controller configuration saved successfully."));
    }

    [HttpGet("lanes")]
    public async Task<IActionResult> GetLanes()
    {
        var result = await _masterService.GetLanesAsync();
        return Ok(ApiResponse<List<LaneDto>>.Ok(result));
    }

    [HttpPost("lanes")]
    public async Task<IActionResult> CreateLane([FromBody] CreateLaneDto dto)
    {
        var result = await _masterService.CreateLaneAsync(dto);
        return Ok(ApiResponse<LaneDto>.Ok(result, "Lane registered and merged with controller successfully."));
    }

    [HttpPut("lanes/{id}")]
    public async Task<IActionResult> UpdateLane(Guid id, [FromBody] UpdateLaneDto dto)
    {
        var result = await _masterService.UpdateLaneAsync(id, dto);
        return Ok(ApiResponse<LaneDto>.Ok(result, "Lane configuration updated successfully."));
    }

    [HttpDelete("lanes/{id}")]
    public async Task<IActionResult> DeleteLane(Guid id)
    {
        var result = await _masterService.DeleteLaneAsync(id);
        return Ok(ApiResponse<bool>.Ok(result, "Lane deleted successfully."));
    }

    [HttpGet("departments")]
    public async Task<IActionResult> GetDepartments()
    {
        var result = await _masterService.GetDepartmentsAsync();
        return Ok(ApiResponse<List<DepartmentDto>>.Ok(result));
    }

    [HttpPost("departments")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentDto dto)
    {
        var result = await _masterService.CreateDepartmentAsync(dto);
        return Ok(ApiResponse<DepartmentDto>.Ok(result, "Department created successfully."));
    }

    [HttpPut("departments/{id:guid}")]
    public async Task<IActionResult> UpdateDepartment(Guid id, [FromBody] UpdateDepartmentDto dto)
    {
        var result = await _masterService.UpdateDepartmentAsync(id, dto);
        return Ok(ApiResponse<DepartmentDto>.Ok(result, "Department updated successfully."));
    }

    [HttpDelete("departments/{id:guid}")]
    public async Task<IActionResult> DeleteDepartment(Guid id)
    {
        var result = await _masterService.DeleteDepartmentAsync(id);
        return Ok(ApiResponse<bool>.Ok(result, "Department deleted successfully."));
    }

    [HttpGet("shifts")]
    public async Task<IActionResult> GetShifts()
    {
        var result = await _masterService.GetShiftsAsync();
        return Ok(ApiResponse<List<ShiftDto>>.Ok(result));
    }

    [HttpGet("devices")]
    public async Task<IActionResult> GetDevices()
    {
        var result = await _masterService.GetDevicesAsync();
        return Ok(ApiResponse<List<DeviceDto>>.Ok(result));
    }

    [HttpPost("devices")]
    public async Task<IActionResult> CreateDevice([FromBody] CreateDeviceDto dto)
    {
        var result = await _masterService.CreateDeviceAsync(dto);
        return Ok(ApiResponse<DeviceDto>.Ok(result, "Device registered successfully."));
    }

    [HttpPut("devices/{id}")]
    public async Task<IActionResult> UpdateDevice(Guid id, [FromBody] UpdateDeviceDto dto)
    {
        var result = await _masterService.UpdateDeviceAsync(id, dto);
        return Ok(ApiResponse<DeviceDto>.Ok(result, "Device updated successfully."));
    }

    [HttpDelete("devices/{id}")]
    public async Task<IActionResult> DeleteDevice(Guid id)
    {
        var success = await _masterService.DeleteDeviceAsync(id);
        return Ok(ApiResponse<bool>.Ok(success, "Device deleted successfully."));
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetSettings()
    {
        var result = await _masterService.GetSettingsAsync();
        return Ok(ApiResponse<List<SystemSettingDto>>.Ok(result));
    }

    [HttpPut("settings/{key}")]
    public async Task<IActionResult> UpdateSetting(string key, [FromBody] string value)
    {
        var success = await _masterService.UpdateSettingAsync(key, value);
        return Ok(ApiResponse<bool>.Ok(success, "Setting updated."));
    }

    // Rank Master Endpoints
    [HttpGet("ranks")]
    public async Task<IActionResult> GetRanks()
    {
        var result = await _masterService.GetRanksAsync();
        return Ok(ApiResponse<List<RankDto>>.Ok(result));
    }

    [HttpPost("ranks")]
    public async Task<IActionResult> CreateRank([FromBody] CreateRankDto dto)
    {
        var result = await _masterService.CreateRankAsync(dto);
        return Ok(ApiResponse<RankDto>.Ok(result, "Rank created successfully."));
    }

    [HttpPut("ranks/{id:guid}")]
    public async Task<IActionResult> UpdateRank(Guid id, [FromBody] UpdateRankDto dto)
    {
        var result = await _masterService.UpdateRankAsync(id, dto);
        return Ok(ApiResponse<RankDto>.Ok(result, "Rank updated successfully."));
    }

    [HttpDelete("ranks/{id:guid}")]
    public async Task<IActionResult> DeleteRank(Guid id)
    {
        var result = await _masterService.DeleteRankAsync(id);
        return Ok(ApiResponse<bool>.Ok(result, "Rank deleted successfully."));
    }

    // Appointment Master Endpoints
    [HttpGet("appointments")]
    public async Task<IActionResult> GetAppointments()
    {
        var result = await _masterService.GetAppointmentsAsync();
        return Ok(ApiResponse<List<AppointmentDto>>.Ok(result));
    }

    [HttpPost("appointments")]
    public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
    {
        var result = await _masterService.CreateAppointmentAsync(dto);
        return Ok(ApiResponse<AppointmentDto>.Ok(result, "Appointment created successfully."));
    }

    [HttpPut("appointments/{id:guid}")]
    public async Task<IActionResult> UpdateAppointment(Guid id, [FromBody] UpdateAppointmentDto dto)
    {
        var result = await _masterService.UpdateAppointmentAsync(id, dto);
        return Ok(ApiResponse<AppointmentDto>.Ok(result, "Appointment updated successfully."));
    }

    [HttpDelete("appointments/{id:guid}")]
    public async Task<IActionResult> DeleteAppointment(Guid id)
    {
        var result = await _masterService.DeleteAppointmentAsync(id);
        return Ok(ApiResponse<bool>.Ok(result, "Appointment deleted successfully."));
    }

    // Visit Purpose Master Endpoints
    [HttpGet("visit-purposes")]
    public async Task<IActionResult> GetVisitPurposes()
    {
        var result = await _masterService.GetVisitPurposesAsync();
        return Ok(ApiResponse<List<VisitPurposeDto>>.Ok(result));
    }

    [HttpPost("visit-purposes")]
    public async Task<IActionResult> CreateVisitPurpose([FromBody] CreateVisitPurposeDto dto)
    {
        var result = await _masterService.CreateVisitPurposeAsync(dto);
        return Ok(ApiResponse<VisitPurposeDto>.Ok(result, "Visit purpose created successfully."));
    }

    [HttpPut("visit-purposes/{id:guid}")]
    public async Task<IActionResult> UpdateVisitPurpose(Guid id, [FromBody] UpdateVisitPurposeDto dto)
    {
        var result = await _masterService.UpdateVisitPurposeAsync(id, dto);
        return Ok(ApiResponse<VisitPurposeDto>.Ok(result, "Visit purpose updated successfully."));
    }

    [HttpDelete("visit-purposes/{id:guid}")]
    public async Task<IActionResult> DeleteVisitPurpose(Guid id)
    {
        var result = await _masterService.DeleteVisitPurposeAsync(id);
        return Ok(ApiResponse<bool>.Ok(result, "Visit purpose deleted successfully."));
    }
}
