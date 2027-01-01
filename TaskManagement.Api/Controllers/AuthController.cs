using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.DTOs.Auth;
using TaskManagement.Api.Services.Interfaces;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("Signup")]
    public async Task<ActionResult<UserDto>> Signup(
        [FromBody] SignupDto dto)
    {
        var result = await _authService.SignupAsync(dto);

        return StatusCode(201, result);
    }

    [HttpPost("Login")]
    public async Task<ActionResult<TokenDto>> Login(
        [FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);

        return Ok(result);
    }
}