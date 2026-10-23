using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using VMFRAM.Application.DTOs;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Constants;
using VMFRAM.Infrastructure.Identity;

namespace VMFRAM.Infrastructure.Services;

public class AuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IConfiguration _config;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IConfiguration config)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _config = config;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.Username);
        if (user == null || !user.IsActive) return null;

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPasswordValid) return null;

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Operator";

        // Retrieve role claims for permissions
        var permissions = new List<string>();
        var roleEntity = await _roleManager.FindByNameAsync(role);
        if (roleEntity != null)
        {
            var claims = await _roleManager.GetClaimsAsync(roleEntity);
            permissions = claims.Where(c => c.Type == "Permission").Select(c => c.Value).ToList();
        }

        if (permissions.Count == 0)
        {
            permissions = GetDefaultPermissionsForRole(role);
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"] ?? "VMFRAM_ARMY_BASE_SECURE_JWT_SECRET_KEY_2026_VERY_SECURE!");
        var expires = DateTime.UtcNow.AddHours(12);

        var claimsList = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.Role, role),
            new("FullName", user.FullName)
        };

        foreach (var perm in permissions)
        {
            claimsList.Add(new Claim("Permission", perm));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claimsList),
            Expires = expires,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _config["Jwt:Issuer"] ?? "VMFRAM.Api",
            Audience = _config["Jwt:Audience"] ?? "VMFRAM.Web"
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);

        return new LoginResponseDto
        {
            Token = tokenHandler.WriteToken(token),
            Username = user.UserName ?? string.Empty,
            FullName = user.FullName,
            Role = role,
            Permissions = permissions,
            ExpiresAt = expires
        };
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var result = new List<UserDto>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            result.Add(new UserDto
            {
                Id = u.Id,
                Username = u.UserName ?? string.Empty,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? "Operator",
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });
        }
        return result;
    }

    public async Task<bool> CreateUserAsync(CreateUserDto dto)
    {
        var existing = await _userManager.FindByNameAsync(dto.Username);
        if (existing != null) return false;

        var user = new ApplicationUser
        {
            UserName = dto.Username,
            FullName = dto.FullName,
            Email = dto.Email,
            IsActive = true,
            CreatedAt = IstClock.Now
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded) return false;

        if (!await _roleManager.RoleExistsAsync(dto.Role))
        {
            var newRole = new ApplicationRole { Name = dto.Role, Description = dto.Role };
            await _roleManager.CreateAsync(newRole);
            var defaultPerms = GetDefaultPermissionsForRole(dto.Role);
            foreach (var p in defaultPerms)
            {
                await _roleManager.AddClaimAsync(newRole, new Claim("Permission", p));
            }
        }

        await _userManager.AddToRoleAsync(user, dto.Role);
        return true;
    }

    public List<PermissionDefinitionDto> GetPermissions()
    {
        return SystemPermissions.All.Select(p => new PermissionDefinitionDto
        {
            Code = p.Code,
            Name = p.Name,
            Category = p.Category,
            Description = p.Description
        }).ToList();
    }

    public async Task<List<RoleDto>> GetRolesAsync()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        var result = new List<RoleDto>();

        foreach (var r in roles)
        {
            var claims = await _roleManager.GetClaimsAsync(r);
            var permissions = claims.Where(c => c.Type == "Permission").Select(c => c.Value).ToList();
            if (permissions.Count == 0)
            {
                permissions = GetDefaultPermissionsForRole(r.Name);
            }

            result.Add(new RoleDto
            {
                Name = r.Name ?? string.Empty,
                Description = r.Description,
                Permissions = permissions
            });
        }

        return result;
    }

    public async Task<bool> UpdateUserAsync(string id, UpdateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        user.FullName = dto.FullName;
        user.Email = dto.Email;
        
        // Prevent deactivating super admin
        if (string.Equals(user.UserName, "admin", StringComparison.OrdinalIgnoreCase))
        {
            user.IsActive = true;
        }
        else
        {
            user.IsActive = dto.IsActive;
        }

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded) return false;

        if (!string.IsNullOrWhiteSpace(dto.Role))
        {
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!await _roleManager.RoleExistsAsync(dto.Role))
            {
                var newRole = new ApplicationRole { Name = dto.Role, Description = dto.Role };
                await _roleManager.CreateAsync(newRole);
            }

            await _userManager.AddToRoleAsync(user, dto.Role);
        }

        return true;
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        // Prevent deleting root admin
        if (string.Equals(user.UserName, "admin", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }

    public async Task<bool> ResetPasswordAsync(string id, ResetPasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
        return result.Succeeded;
    }

    public async Task<bool> ToggleUserStatusAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        // Prevent disabling root admin
        if (string.Equals(user.UserName, "admin", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        user.IsActive = !user.IsActive;
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    public async Task<bool> CreateRoleAsync(CreateRoleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return false;
        if (await _roleManager.RoleExistsAsync(dto.Name)) return false;

        var role = new ApplicationRole
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty
        };

        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded) return false;

        if (dto.Permissions != null && dto.Permissions.Count > 0)
        {
            foreach (var perm in dto.Permissions.Distinct())
            {
                await _roleManager.AddClaimAsync(role, new Claim("Permission", perm));
            }
        }
        else
        {
            var defaults = GetDefaultPermissionsForRole(dto.Name);
            foreach (var perm in defaults)
            {
                await _roleManager.AddClaimAsync(role, new Claim("Permission", perm));
            }
        }

        return true;
    }

    public async Task<bool> UpdateRoleAsync(string roleName, UpdateRoleDto dto)
    {
        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null) return false;

        if (!string.IsNullOrWhiteSpace(dto.Description))
        {
            role.Description = dto.Description.Trim();
            await _roleManager.UpdateAsync(role);
        }

        // Remove existing permission claims
        var existingClaims = await _roleManager.GetClaimsAsync(role);
        var permClaims = existingClaims.Where(c => c.Type == "Permission").ToList();
        foreach (var c in permClaims)
        {
            await _roleManager.RemoveClaimAsync(role, c);
        }

        // Add updated permissions
        if (dto.Permissions != null)
        {
            foreach (var perm in dto.Permissions.Distinct())
            {
                await _roleManager.AddClaimAsync(role, new Claim("Permission", perm));
            }
        }

        return true;
    }

    public async Task<bool> DeleteRoleAsync(string roleName)
    {
        var protectedRoles = new[] { "Super Administrator", "Security Supervisor", "Gate Security Operator" };
        if (protectedRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null) return false;

        var result = await _roleManager.DeleteAsync(role);
        return result.Succeeded;
    }

    public static List<string> GetDefaultPermissionsForRole(string? role)
    {
        return role switch
        {
            "Super Administrator" => SystemPermissions.All.Select(p => p.Code).ToList(),
            "System Administrator" => new List<string>
            {
                SystemPermissions.DashboardView,
                SystemPermissions.MonitoringLive,
                SystemPermissions.VisitorsRead,
                SystemPermissions.VisitorsRegister,
                SystemPermissions.VisitorsApprove,
                SystemPermissions.VisitorsCheckIn,
                SystemPermissions.VehiclesRead,
                SystemPermissions.VehiclesWrite,
                SystemPermissions.MovementsRecord,
                SystemPermissions.EmployeesRead,
                SystemPermissions.EmployeesWrite,
                SystemPermissions.AttendanceRead,
                SystemPermissions.MastersRead,
                SystemPermissions.MastersWrite,
                SystemPermissions.DevicesManage,
                SystemPermissions.ReportsView,
                SystemPermissions.ReportsExport,
                SystemPermissions.AuditView,
                SystemPermissions.UsersManage,
                SystemPermissions.RolesManage,
                SystemPermissions.SettingsManage
            },
            "Security Supervisor" => new List<string>
            {
                SystemPermissions.DashboardView,
                SystemPermissions.MonitoringLive,
                SystemPermissions.MonitoringOverride,
                SystemPermissions.VisitorsRead,
                SystemPermissions.VisitorsRegister,
                SystemPermissions.VisitorsApprove,
                SystemPermissions.VisitorsCheckIn,
                SystemPermissions.VehiclesRead,
                SystemPermissions.MovementsRecord,
                SystemPermissions.EmployeesRead,
                SystemPermissions.AttendanceRead,
                SystemPermissions.AttendanceCorrect,
                SystemPermissions.MastersRead,
                SystemPermissions.ReportsView,
                SystemPermissions.ReportsExport,
                SystemPermissions.AuditView
            },
            "Gate Security Operator" => new List<string>
            {
                SystemPermissions.DashboardView,
                SystemPermissions.MonitoringLive,
                SystemPermissions.VisitorsRead,
                SystemPermissions.VisitorsRegister,
                SystemPermissions.VisitorsCheckIn,
                SystemPermissions.VehiclesRead,
                SystemPermissions.VehiclesWrite,
                SystemPermissions.MovementsRecord,
                SystemPermissions.MastersRead
            },
            "Attendance/HR Operator" => new List<string>
            {
                SystemPermissions.EmployeesRead,
                SystemPermissions.EmployeesWrite,
                SystemPermissions.AttendanceRead,
                SystemPermissions.AttendanceCorrect,
                SystemPermissions.ReportsView,
                SystemPermissions.ReportsExport
            },
            "Reporting/Auditor" => new List<string>
            {
                SystemPermissions.ReportsView,
                SystemPermissions.ReportsExport,
                SystemPermissions.AuditView,
                SystemPermissions.VisitorsRead,
                SystemPermissions.VehiclesRead,
                SystemPermissions.EmployeesRead,
                SystemPermissions.AttendanceRead,
                SystemPermissions.MastersRead
            },
            _ => new List<string> { SystemPermissions.DashboardView, SystemPermissions.MastersRead }
        };
    }
}
