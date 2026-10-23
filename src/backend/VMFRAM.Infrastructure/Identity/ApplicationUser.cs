using Microsoft.AspNetCore.Identity;
using VMFRAM.Domain.Common;

namespace VMFRAM.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string ArmyNumber { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = IstClock.Now;
}

public class ApplicationRole : IdentityRole
{
    public string Description { get; set; } = string.Empty;
}
