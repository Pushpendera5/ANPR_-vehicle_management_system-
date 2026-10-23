using System;
using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class UserNotification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TargetUserId { get; set; } = string.Empty; // ApplicationUser Id
    public string TargetUsername { get; set; } = string.Empty; // e.g. "admin", "supervisor", "col.sharma"
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Category { get; set; } = "VisitorPass"; // "VisitorPass", "CheckIn", "SecurityAlert", "System"
    public string? ReferenceId { get; set; } // Visitor Id or Visit Id
    public bool IsRead { get; set; } = false;
    public DateTimeOffset CreatedAt { get; set; } = IstClock.Now;
}
