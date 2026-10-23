using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using VMFRAM.Api.Hubs;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/visitors")]
[Authorize]
public class VisitorsController : ControllerBase
{
    private readonly IVisitorService _visitorService;
    private readonly IHubContext<DashboardHub> _hub;

    public VisitorsController(IVisitorService visitorService, IHubContext<DashboardHub> hub)
    {
        _visitorService = visitorService;
        _hub = hub;
    }

    [HttpGet]
    public async Task<IActionResult> GetVisitors(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] bool? expiringSoon,
        [FromQuery] bool? currentlyInside,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        var result = await _visitorService.GetVisitorsAsync(search, status, expiringSoon, currentlyInside, page, pageSize);
        return Ok(ApiResponse<PagedResult<VisitorDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetVisitorById(Guid id)
    {
        var result = await _visitorService.GetVisitorByIdAsync(id);
        if (result == null) return NotFound(ApiResponse<string>.Fail("Visitor not found."));
        return Ok(ApiResponse<VisitorDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> RegisterVisitor([FromBody] CreateVisitorDto dto)
    {
        var username = User.Identity?.Name ?? "operator";
        var result = await _visitorService.RegisterVisitorAsync(dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("VisitorRegistered", result);
        return CreatedAtAction(nameof(GetVisitorById), new { id = result.Id }, ApiResponse<VisitorDto>.Ok(result, "Visitor registered successfully."));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateVisitor(Guid id, [FromBody] UpdateVisitorDto dto)
    {
        var username = User.Identity?.Name ?? "operator";
        var result = await _visitorService.UpdateVisitorAsync(id, dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("VisitorUpdated", result);
        return Ok(ApiResponse<VisitorDto>.Ok(result, "Visitor updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteVisitor(Guid id)
    {
        var username = User.Identity?.Name ?? "supervisor";
        var success = await _visitorService.DeleteVisitorAsync(id, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Visitor not found."));
        return Ok(ApiResponse<string>.Ok("Visitor deleted successfully."));
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> ApproveVisitor(Guid id, [FromBody] VisitorApprovalActionDto dto)
    {
        var username = User.Identity?.Name ?? "supervisor";
        var success = await _visitorService.ApproveVisitorAsync(id, dto, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Visitor not found."));
        await _hub.Clients.Group("DashboardClients").SendAsync("VisitorApprovalStatusChanged", new { id, status = "Authorized" });
        return Ok(ApiResponse<string>.Ok("Visitor approved successfully."));
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> RejectVisitor(Guid id, [FromBody] VisitorApprovalActionDto dto)
    {
        var username = User.Identity?.Name ?? "supervisor";
        var success = await _visitorService.RejectVisitorAsync(id, dto, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Visitor not found."));
        await _hub.Clients.Group("DashboardClients").SendAsync("VisitorApprovalStatusChanged", new { id, status = "Rejected" });
        return Ok(ApiResponse<string>.Ok("Visitor clearance rejected."));
    }

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInVisitorDto dto)
    {
        var username = User.Identity?.Name ?? "gateop";
        var result = await _visitorService.CheckInVisitorAsync(dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("VisitorCheckIn", result);
        return Ok(ApiResponse<VisitorVisitDto>.Ok(result, "Visitor checked in successfully."));
    }

    [HttpPost("visits/{visitId:guid}/checkout")]
    public async Task<IActionResult> CheckOut(Guid visitId, [FromBody] CheckOutVisitorDto dto)
    {
        var username = User.Identity?.Name ?? "gateop";
        var result = await _visitorService.CheckOutVisitorAsync(visitId, dto, username);
        await _hub.Clients.Group("DashboardClients").SendAsync("VisitorCheckOut", result);
        return Ok(ApiResponse<VisitorVisitDto>.Ok(result, "Visitor checked out successfully."));
    }

    [HttpGet("{id:guid}/visits")]
    public async Task<IActionResult> GetVisitorVisits(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 15)
    {
        var result = await _visitorService.GetVisitorVisitsAsync(id, page: page, pageSize: pageSize);
        return Ok(ApiResponse<PagedResult<VisitorVisitDto>>.Ok(result));
    }

    [HttpGet("visits/all")]
    public async Task<IActionResult> GetAllVisits(
        [FromQuery] string? search,
        [FromQuery] DateTimeOffset? fromDate,
        [FromQuery] DateTimeOffset? toDate,
        [FromQuery] string? status,
        [FromQuery] Guid? gateId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _visitorService.GetVisitorVisitsAsync(null, search, fromDate, toDate, status, gateId, page, pageSize);
        return Ok(ApiResponse<PagedResult<VisitorVisitDto>>.Ok(result));
    }

    [HttpGet("currently-inside")]
    public async Task<IActionResult> GetCurrentlyInside()
    {
        var result = await _visitorService.GetCurrentlyInsideVisitorsAsync();
        return Ok(ApiResponse<List<VisitorVisitDto>>.Ok(result));
    }

    [HttpGet("expiring-soon")]
    public async Task<IActionResult> GetExpiringSoon([FromQuery] int days = 1)
    {
        var result = await _visitorService.GetExpiringPermissionsAsync(days);
        return Ok(ApiResponse<List<VisitorDto>>.Ok(result));
    }
}
