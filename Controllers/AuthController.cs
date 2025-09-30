using Microsoft.AspNetCore.Mvc;
using Million.Api.Application.Interfaces;
using Million.Api.Application.DTOs;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost]
    [Route("Login")]
    public async Task<IActionResult> Login(CancellationToken ct, LoginRequestDto loginRequestDto)
    {
        try
        {
            var result = await _authService.LoginAsync(loginRequestDto, ct);

            if (result.IsFailure)
            {
                return Unauthorized(result.Error);
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    [Route("Logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        try
        {
            var result = await _authService.LogoutAsync(ct);

            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    [Route("Refresh")]
    public async Task<IActionResult> Refresh(CancellationToken ct)
    {
        try
        {
            var result = await _authService.RefreshTokenAsync(ct);

            if (result.IsFailure)
            {
                return Unauthorized(result.Error);
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}