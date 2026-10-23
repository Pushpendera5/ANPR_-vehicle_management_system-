using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using VMFRAM.Api.Hubs;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.IntegrationContracts.Contracts;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;
    private readonly IHubContext<DashboardHub> _hub;

    public AttendanceController(IAttendanceService attendanceService, IHubContext<DashboardHub> hub)
    {
        _attendanceService = attendanceService;
        _hub = hub;
    }

    [HttpGet("sessions")]
    public async Task<IActionResult> GetAttendanceSessions(
        [FromQuery] DateTime? date,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? search,
        [FromQuery] string? department,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        var result = await _attendanceService.GetAttendanceSessionsAsync(date, fromDate, toDate, search, department, page, pageSize);
        return Ok(ApiResponse<PagedResult<AttendanceSessionDto>>.Ok(result));
    }

    [HttpPost("events")]
    [AllowAnonymous]
    public async Task<IActionResult> IngestAttendanceEvent([FromBody] AttendanceIngestionContract contract)
    {
        var result = await _attendanceService.ProcessAttendanceEventAsync(contract);
        await _hub.Clients.Group("DashboardClients").SendAsync("AttendanceRecorded", result);
        return Ok(ApiResponse<AttendanceEventDto>.Ok(result, "Attendance event processed successfully."));
    }

    [HttpPost("corrections")]
    public async Task<IActionResult> CorrectAttendance([FromBody] AttendanceCorrectionRequestDto dto)
    {
        var username = User.Identity?.Name ?? "hrop";
        var success = await _attendanceService.CorrectAttendanceAsync(dto, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Attendance session not found."));
        await _hub.Clients.Group("DashboardClients").SendAsync("AttendanceCorrected", dto);
        return Ok(ApiResponse<string>.Ok("Attendance corrected and audited."));
    }

    [HttpGet("today-summary")]
    public async Task<IActionResult> GetTodaySummary()
    {
        var result = await _attendanceService.GetTodayAttendanceSummaryAsync();
        return Ok(ApiResponse<List<AttendanceSessionDto>>.Ok(result));
    }
}
