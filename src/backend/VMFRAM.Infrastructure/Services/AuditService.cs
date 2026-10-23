using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly VmframDbContext _db;

    public AuditService(VmframDbContext db)
    {
        _db = db;
    }

    public async Task LogAsync(
        string? userId,
        string userName,
        string action,
        string entityName,
        string entityId,
        string? oldValues,
        string? newValues,
        string? reason,
        string? ipAddress)
    {
        var log = new AuditLog
        {
            UserId = userId,
            UserName = string.IsNullOrWhiteSpace(userName) ? "System" : userName,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            OldValues = oldValues,
            NewValues = newValues,
            Reason = reason,
            IpAddress = ipAddress,
            Timestamp = IstClock.Now
        };

        _db.AuditLogs.Add(log);
        await _db.SaveChangesAsync();
    }
}
