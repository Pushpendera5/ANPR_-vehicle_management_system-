using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VMFRAM.Api.Hubs;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Infrastructure.Data;
using VMFRAM.Infrastructure.Identity;

namespace VMFRAM.Api.Services;

public class NotificationService : INotificationService
{
    private readonly VmframDbContext _db;
    private readonly IHubContext<DashboardHub> _hubContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        VmframDbContext db,
        IHubContext<DashboardHub> hubContext,
        UserManager<ApplicationUser> userManager,
        ILogger<NotificationService> logger)
    {
        _db = db;
        _hubContext = hubContext;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<UserNotificationDto> CreateNotificationAsync(CreateNotificationDto dto)
    {
        string targetUserId = string.Empty;
        string resolvedUsername = dto.TargetUsername?.Trim() ?? string.Empty;

        // Try to match registered user by username or full name
        if (!string.IsNullOrWhiteSpace(resolvedUsername))
        {
            var user = await _userManager.FindByNameAsync(resolvedUsername);
            if (user == null)
            {
                user = await _userManager.Users.FirstOrDefaultAsync(u =>
                    u.FullName.ToLower() == resolvedUsername.ToLower() ||
                    u.UserName!.ToLower() == resolvedUsername.ToLower());
            }

            if (user != null)
            {
                targetUserId = user.Id;
                resolvedUsername = user.UserName ?? resolvedUsername;
            }
        }

        var entity = new UserNotification
        {
            Id = Guid.NewGuid(),
            TargetUserId = targetUserId,
            TargetUsername = resolvedUsername,
            Title = dto.Title,
            Message = dto.Message,
            Category = dto.Category ?? "VisitorPass",
            ReferenceId = dto.ReferenceId,
            IsRead = false,
            CreatedAt = IstClock.Now
        };

        _db.UserNotifications.Add(entity);
        await _db.SaveChangesAsync();

        var notificationDto = new UserNotificationDto
        {
            Id = entity.Id,
            TargetUserId = entity.TargetUserId,
            TargetUsername = entity.TargetUsername,
            Title = entity.Title,
            Message = entity.Message,
            Category = entity.Category,
            ReferenceId = entity.ReferenceId,
            IsRead = entity.IsRead,
            CreatedAt = entity.CreatedAt
        };

        try
        {
            await _hubContext.Clients.Group("DashboardClients").SendAsync("ReceiveNotification", notificationDto);
            _logger.LogInformation("Dispatched notification {Id} to {TargetUsername}: {Title}", entity.Id, entity.TargetUsername, entity.Title);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to broadcast notification via SignalR");
        }

        return notificationDto;
    }

    public async Task<List<UserNotificationDto>> GetUserNotificationsAsync(string username, bool? unreadOnly = null)
    {
        var clean = username.Trim().ToLowerInvariant();

        // Also check if user has a FullName we should match
        var user = await _userManager.FindByNameAsync(username);
        var fullName = user?.FullName?.Trim().ToLowerInvariant();

        var query = _db.UserNotifications.AsNoTracking().AsQueryable();

        query = query.Where(n =>
            n.TargetUsername.ToLower() == clean ||
            (fullName != null && n.TargetUsername.ToLower() == fullName) ||
            n.TargetUsername == "*" ||
            n.TargetUsername.ToLower() == "all");

        if (unreadOnly == true)
        {
            query = query.Where(n => !n.IsRead);
        }

        var list = await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(100)
            .ToListAsync();

        return list.Select(n => new UserNotificationDto
        {
            Id = n.Id,
            TargetUserId = n.TargetUserId,
            TargetUsername = n.TargetUsername,
            Title = n.Title,
            Message = n.Message,
            Category = n.Category,
            ReferenceId = n.ReferenceId,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        }).ToList();
    }

    public async Task<int> GetUnreadCountAsync(string username)
    {
        var clean = username.Trim().ToLowerInvariant();
        var user = await _userManager.FindByNameAsync(username);
        var fullName = user?.FullName?.Trim().ToLowerInvariant();

        return await _db.UserNotifications
            .AsNoTracking()
            .CountAsync(n => !n.IsRead && (
                n.TargetUsername.ToLower() == clean ||
                (fullName != null && n.TargetUsername.ToLower() == fullName) ||
                n.TargetUsername == "*" ||
                n.TargetUsername.ToLower() == "all"));
    }

    public async Task<bool> MarkAsReadAsync(Guid notificationId, string username)
    {
        var item = await _db.UserNotifications.FirstOrDefaultAsync(n => n.Id == notificationId);
        if (item == null) return false;

        item.IsRead = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MarkAllAsReadAsync(string username)
    {
        var clean = username.Trim().ToLowerInvariant();
        var user = await _userManager.FindByNameAsync(username);
        var fullName = user?.FullName?.Trim().ToLowerInvariant();

        var unread = await _db.UserNotifications
            .Where(n => !n.IsRead && (
                n.TargetUsername.ToLower() == clean ||
                (fullName != null && n.TargetUsername.ToLower() == fullName) ||
                n.TargetUsername == "*" ||
                n.TargetUsername.ToLower() == "all"))
            .ToListAsync();

        foreach (var item in unread)
        {
            item.IsRead = true;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ClearAllAsync(string username)
    {
        var clean = username.Trim().ToLowerInvariant();
        var user = await _userManager.FindByNameAsync(username);
        var fullName = user?.FullName?.Trim().ToLowerInvariant();

        var items = await _db.UserNotifications
            .Where(n =>
                n.TargetUsername.ToLower() == clean ||
                (fullName != null && n.TargetUsername.ToLower() == fullName) ||
                n.TargetUsername == "*" ||
                n.TargetUsername.ToLower() == "all")
            .ToListAsync();

        _db.UserNotifications.RemoveRange(items);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task NotifyHostForVisitorPassAsync(string hostIdentifier, string visitorName, string mobileNumber, string purpose, string? passNumber, Guid? visitorId)
    {
        if (string.IsNullOrWhiteSpace(hostIdentifier)) return;

        var title = $"📋 New Visitor Pass Issued: {visitorName}";
        var passRef = !string.IsNullOrWhiteSpace(passNumber) ? $" Pass: {passNumber}." : "";
        var message = $"Visitor {visitorName} (Ph: {mobileNumber}) has registered to meet you for '{purpose}'.{passRef} Security clearance status active.";

        await CreateNotificationAsync(new CreateNotificationDto
        {
            TargetUsername = hostIdentifier.Trim(),
            Title = title,
            Message = message,
            Category = "VisitorPass",
            ReferenceId = visitorId?.ToString()
        });
    }

    public async Task NotifyHostForVisitorCheckInAsync(string hostIdentifier, string visitorName, string gateName, string? passNumber, Guid? visitId)
    {
        if (string.IsNullOrWhiteSpace(hostIdentifier)) return;

        var title = $"🚪 Visitor Arrival: {visitorName} at {gateName}";
        var passRef = !string.IsNullOrWhiteSpace(passNumber) ? $" Pass #{passNumber}." : "";
        var message = $"Visitor {visitorName} has verified and checked in at {gateName}.{passRef} They are proceeding towards your designated meeting location.";

        await CreateNotificationAsync(new CreateNotificationDto
        {
            TargetUsername = hostIdentifier.Trim(),
            Title = title,
            Message = message,
            Category = "CheckIn",
            ReferenceId = visitId?.ToString()
        });
    }
}
