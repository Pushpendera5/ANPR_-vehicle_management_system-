using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using VMFRAM.Api.Hubs;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/employees")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IHubContext<DashboardHub> _hub;

    public EmployeesController(IEmployeeService employeeService, IHubContext<DashboardHub> hub)
    {
        _employeeService = employeeService;
        _hub = hub;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees(
        [FromQuery] string? search,
        [FromQuery] string? department,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        var result = await _employeeService.GetEmployeesAsync(search, department, status, page, pageSize);
        return Ok(ApiResponse<PagedResult<EmployeeDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetEmployeeById(Guid id)
    {
        var result = await _employeeService.GetEmployeeByIdAsync(id);
        if (result == null) return NotFound(ApiResponse<string>.Fail("Employee not found."));
        return Ok(ApiResponse<EmployeeDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> RegisterEmployee([FromBody] CreateEmployeeDto dto)
    {
        var username = User.Identity?.Name ?? "admin";
        var result = await _employeeService.RegisterEmployeeAsync(dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("EmployeeRegistered", result);
        return CreatedAtAction(nameof(GetEmployeeById), new { id = result.Id }, ApiResponse<EmployeeDto>.Ok(result, "Employee registered successfully."));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeDto dto)
    {
        var username = User.Identity?.Name ?? "admin";
        var result = await _employeeService.UpdateEmployeeAsync(id, dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("EmployeeUpdated", result);
        return Ok(ApiResponse<EmployeeDto>.Ok(result, "Employee updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEmployee(Guid id)
    {
        var username = User.Identity?.Name ?? "admin";
        var success = await _employeeService.DeleteEmployeeAsync(id, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Employee not found."));
        return Ok(ApiResponse<string>.Ok("Employee deleted successfully."));
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> ActivateEmployee(Guid id)
    {
        var username = User.Identity?.Name ?? "admin";
        var success = await _employeeService.ActivateEmployeeAsync(id, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Employee not found."));
        await _hub.Clients.Group("DashboardClients").SendAsync("EmployeeStatusChanged", new { id, status = "Authorized" });
        return Ok(ApiResponse<string>.Ok("Employee authorized successfully."));
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateEmployee(Guid id, [FromBody] string reason)
    {
        var username = User.Identity?.Name ?? "admin";
        var success = await _employeeService.DeactivateEmployeeAsync(id, reason, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Employee not found."));
        await _hub.Clients.Group("DashboardClients").SendAsync("EmployeeStatusChanged", new { id, status = "Unauthorized", reason });
        return Ok(ApiResponse<string>.Ok("Employee marked unauthorized."));
    }

    [HttpGet("{id:guid}/attendance")]
    public async Task<IActionResult> GetEmployeeAttendance(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 15)
    {
        var result = await _employeeService.GetEmployeeAttendanceHistoryAsync(id, page, pageSize);
        return Ok(ApiResponse<PagedResult<AttendanceEventDto>>.Ok(result));
    }
}
