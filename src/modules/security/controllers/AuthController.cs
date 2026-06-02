using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ModularCommerceApi.modules.security.models;
using ModularCommerceApi.modules.security.services;

namespace ModularCommerceApi.modules.security.controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await authService.RegisterAsync(request);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await authService.LoginAsync(request);
        return Ok(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await authService.LogoutAsync();
        return NoContent();
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        await authService.ChangePasswordAsync(request);
        return Ok(new { message = "Password changed successfully" });
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    [HttpGet]
    public IActionResult GetInfo() => Ok(authService.GetSummary());
}