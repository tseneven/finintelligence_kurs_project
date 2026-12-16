using API.Infrastructure.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.Application.Auth.Models;
using API.Application.Auth;
using API.Web.Contracts.Auth;

namespace API.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(AuthService authService, RefreshTokenService refreshTokens) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginReq)
    {
        try
        {
            var token = await authService.LoginAsync(loginReq.Email, loginReq.Password);

            switch (token.LoginResult)
            {
                case LoginResult.NotFound:
                {
                    Logger.Warn($"Попытались авторизироваться на {loginReq.Email}, но таких незнаем");
                    return NotFound();
                }
                case LoginResult.InvalidPassword:
                {
                    Logger.Warn($"Попытались авторизироваться на {loginReq.Email}, а пароль-то неверный, проверЬ!");
                    return StatusCode(403);
                }
                case LoginResult.Unknown:
                    return StatusCode(500);
                case LoginResult.Success:
                    return Ok(token);
                default:
                    return StatusCode(500);
            }
        }
        catch (Exception ex)
        {
            Logger.Error("Упс... А не получилось авторизоваться", ex);
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
    {
        var tokens = await refreshTokens.RotateAsync(request.RefreshToken);
        if (tokens is null)
            return Unauthorized();

        return Ok(tokens);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        var exp = User.FindFirstValue(JwtRegisteredClaimNames.Exp);
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            || !Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out var jti)
            || !long.TryParse(exp, out var seconds))
            return Unauthorized();

        var result = await refreshTokens.LogoutAsync(
            request.RefreshToken, userId, jti, DateTimeOffset.FromUnixTimeSeconds(seconds));
        if (!result)
            return Unauthorized();

        return NoContent();
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            var result = await authService.Register(registerDto.Email, registerDto.Password);
            switch (result)
            {
                case RegisterResult.AlreadyExists:
                    Logger.Warn($"Такая запись уже есть");
                    return BadRequest();
                case RegisterResult.Error:
                    return StatusCode(500);
                case RegisterResult.Success:
                    return Ok(result);
                default:
                    return StatusCode(500);
            }
        }
        catch (Exception ex)
        {
            Logger.Error("Упс... А не зарегистрироваться не получилось", ex);
            return StatusCode(500, ex.Message);
        }
    }
}
