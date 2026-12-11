using Application.Services;
using Infrastructure.Authentication;
using Application.DTOs.Responses;
using Application.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebApi.DTOs.Requests;
using WebApi.Extensions;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserService userService, TokenService tokenService, IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting(RateLimitingExtensions.AuthenticationPolicy)]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request, [FromServices] IValidator<RegisterRequest> validator, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var user = await userService.CreateUserAsync(request.Username, request.Password);
        return StatusCode(StatusCodes.Status201Created, user);
    }

    [HttpPost("login")]
    [EnableRateLimiting(RateLimitingExtensions.AuthenticationPolicy)]
    public async Task<ActionResult<UserResponse>> Login(LoginRequest request)
    {
        var user = await userService.AuthenticateAsync(request.Username, request.Password);
        var (token, expiresAt) = tokenService.GenerateToken(user);
        Response.Cookies.Append("jwt", token, GetCookieOptions(expiresAt));
        return Ok(user);
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("jwt", GetCookieOptions());
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> Me()
    {
        if (!Guid.TryParse(User.FindFirst("userId")?.Value, out var userId)) throw new UnauthorizedException("Invalid user session.");

        var user = await userService.GetUserByIdAsync(userId);
        return Ok(user);
    }

    private CookieOptions GetCookieOptions(DateTimeOffset? expires = null)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = !environment.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = expires
        };
    }
}
