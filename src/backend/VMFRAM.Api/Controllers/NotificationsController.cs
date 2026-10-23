using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] bool? unreadOnly)
    {
        var username = User.Identity?.Name ?? "admin";
        var notifications = await _notificationService.GetUserNotificationsAsync(username, unreadOnly);
        return Ok(ApiResponse<List<UserNotificationDto>>.Ok(notifications));
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var username = User.Identity?.Name ?? "admin";
        var count = await _notificationService.GetUnreadCountAsync(username);
        return Ok(ApiResponse<int>.Ok(count));
    }

    [HttpPost("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var username = User.Identity?.Name ?? "admin";
        var success = await _notificationService.MarkAsReadAsync(id, username);
        if (!success) return NotFound(ApiResponse<string>.Fail("Notification not found."));
        return Ok(ApiResponse<string>.Ok("Marked as read."));
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var username = User.Identity?.Name ?? "admin";
        await _notificationService.MarkAllAsReadAsync(username);
        return Ok(ApiResponse<string>.Ok("All notifications marked as read."));
    }

    [HttpDelete]
    public async Task<IActionResult> ClearAll()
    {
        var username = User.Identity?.Name ?? "admin";
        await _notificationService.ClearAllAsync(username);
        return Ok(ApiResponse<string>.Ok("All notifications cleared."));
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendNotification([FromBody] CreateNotificationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TargetUsername) || string.IsNullOrWhiteSpace(dto.Title))
        {
            return BadRequest(ApiResponse<string>.Fail("Target username and title are required."));
        }

        var result = await _notificationService.CreateNotificationAsync(dto);
        return Ok(ApiResponse<UserNotificationDto>.Ok(result, "Notification dispatched successfully."));
    }
}
