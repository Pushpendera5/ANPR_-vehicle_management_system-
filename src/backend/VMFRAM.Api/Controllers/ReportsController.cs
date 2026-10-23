using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("vehicles/export")]
    public async Task<IActionResult> ExportVehicleReport([FromQuery] ReportFilterDto filter)
    {
        var bytes = await _reportService.ExportVehicleReportCsvAsync(filter);
        return File(bytes, "text/csv", $"vehicle_report_{IstClock.DateTimeNow:yyyyMMdd_HHmmss}.csv");
    }

    [HttpGet("visitors/export")]
    public async Task<IActionResult> ExportVisitorReport([FromQuery] ReportFilterDto filter)
    {
        var bytes = await _reportService.ExportVisitorReportCsvAsync(filter);
        return File(bytes, "text/csv", $"visitor_report_{IstClock.DateTimeNow:yyyyMMdd_HHmmss}.csv");
    }

    [HttpGet("attendance/export")]
    public async Task<IActionResult> ExportAttendanceReport([FromQuery] ReportFilterDto filter)
    {
        var bytes = await _reportService.ExportAttendanceReportCsvAsync(filter);
        return File(bytes, "text/csv", $"attendance_report_{IstClock.DateTimeNow:yyyyMMdd_HHmmss}.csv");
    }
}
