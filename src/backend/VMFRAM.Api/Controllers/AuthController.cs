using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Infrastructure.Services;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        if (response == null)
            return Unauthorized(ApiResponse<string>.Fail("Invalid credentials or user account is disabled."));

        return Ok(ApiResponse<LoginResponseDto>.Ok(response, "Login successful"));
    }

    [HttpGet("users")]
    [Authorize]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _authService.GetUsersAsync();
        return Ok(ApiResponse<List<UserDto>>.Ok(users));
    }

    [HttpPost("users")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var success = await _authService.CreateUserAsync(dto);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Failed to create user or username already exists."));
        return Ok(ApiResponse<string>.Ok("User created successfully."));
    }

    [HttpPut("users/{id}")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserDto dto)
    {
        var success = await _authService.UpdateUserAsync(id, dto);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Failed to update user or user not found."));
        return Ok(ApiResponse<string>.Ok("User updated successfully."));
    }

    [HttpDelete("users/{id}")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var success = await _authService.DeleteUserAsync(id);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Cannot delete this user account. Root administrator accounts cannot be deleted."));
        return Ok(ApiResponse<string>.Ok("User deleted successfully."));
    }

    [HttpPost("users/{id}/reset-password")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> ResetPassword(string id, [FromBody] ResetPasswordDto dto)
    {
        var success = await _authService.ResetPasswordAsync(id, dto);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Failed to reset password. Password must satisfy security requirements (min 6 chars, uppercase, lowercase, special character)."));
        return Ok(ApiResponse<string>.Ok("Password reset successfully."));
    }

    [HttpPatch("users/{id}/toggle-status")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> ToggleUserStatus(string id)
    {
        var success = await _authService.ToggleUserStatusAsync(id);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Failed to toggle status. Root administrator cannot be deactivated."));
        return Ok(ApiResponse<string>.Ok("User account status toggled successfully."));
    }

    [HttpGet("permissions")]
    [Authorize]
    public IActionResult GetPermissions()
    {
        var permissions = _authService.GetPermissions();
        return Ok(ApiResponse<List<PermissionDefinitionDto>>.Ok(permissions));
    }

    [HttpGet("roles")]
    [Authorize]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _authService.GetRolesAsync();
        return Ok(ApiResponse<List<RoleDto>>.Ok(roles));
    }

    [HttpPost("roles")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto)
    {
        var success = await _authService.CreateRoleAsync(dto);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Failed to create role or role already exists."));
        return Ok(ApiResponse<string>.Ok("Role created successfully."));
    }

    [HttpPut("roles/{roleName}")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> UpdateRole(string roleName, [FromBody] UpdateRoleDto dto)
    {
        var success = await _authService.UpdateRoleAsync(roleName, dto);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Failed to update role or role not found."));
        return Ok(ApiResponse<string>.Ok("Role privileges updated successfully."));
    }

    [HttpDelete("roles/{roleName}")]
    [Authorize(Roles = "Super Administrator,System Administrator")]
    public async Task<IActionResult> DeleteRole(string roleName)
    {
        var success = await _authService.DeleteRoleAsync(roleName);
        if (!success) return BadRequest(ApiResponse<string>.Fail("Protected system roles cannot be deleted."));
        return Ok(ApiResponse<string>.Ok("Role deleted successfully."));
    }
}
