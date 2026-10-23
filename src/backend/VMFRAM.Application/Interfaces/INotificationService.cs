using VMFRAM.Application.DTOs;

namespace VMFRAM.Application.Interfaces;

public interface INotificationService
{
    Task<UserNotificationDto> CreateNotificationAsync(CreateNotificationDto dto);
    Task<List<UserNotificationDto>> GetUserNotificationsAsync(string username, bool? unreadOnly = null);
    Task<int> GetUnreadCountAsync(string username);
    Task<bool> MarkAsReadAsync(Guid notificationId, string username);
    Task<bool> MarkAllAsReadAsync(string username);
    Task<bool> ClearAllAsync(string username);
    Task NotifyHostForVisitorPassAsync(string hostIdentifier, string visitorName, string mobileNumber, string purpose, string? passNumber, Guid? visitorId);
    Task NotifyHostForVisitorCheckInAsync(string hostIdentifier, string visitorName, string gateName, string? passNumber, Guid? visitId);
}
