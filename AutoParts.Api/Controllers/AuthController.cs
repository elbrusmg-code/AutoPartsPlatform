using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AutoParts.Api.Common.Auth;
using AutoParts.Api.Common.Extensions;
using AutoParts.Api.Common.Models;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Identity.Dtos;
using AutoParts.Business.Features.Identity.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly AuthCookieService _authCookies;

    public AuthController(IAuthService authService, AuthCookieService authCookies)
    {
        _authService = authService;
        _authCookies = authCookies;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request, cancellationToken);
        return ToSafeAuthActionResult(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        return ToSafeAuthActionResult(result);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new RefreshTokenRequest();
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            request.RefreshToken = Request.Cookies[_authCookies.RefreshTokenCookieName] ?? string.Empty;

        var result = await _authService.RefreshTokenAsync(request, cancellationToken);
        if (!result.Succeeded)
            _authCookies.ClearAuthCookies(Response);

        return ToSafeAuthActionResult(result);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new LogoutRequest();
        var userId = GetCurrentUserId();
        if (userId.HasValue)
            request.UserId = userId.Value;

        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            request.RefreshToken = Request.Cookies[_authCookies.RefreshTokenCookieName] ?? string.Empty;

        var result = await _authService.LogoutAsync(request, cancellationToken);
        _authCookies.ClearAuthCookies(Response);

        return result.ToActionResult(this);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _authService.GetProfileAsync(userId.Value, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult RefreshCsrfToken()
    {
        _authCookies.RefreshXsrfCookie(Response);
        return NoContent();
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User.FindFirstValue("sub");

        return int.TryParse(value, out var userId) ? userId : null;
    }

    private IActionResult ToSafeAuthActionResult(ServiceResult<AuthResponseDto> result)
    {
        if (!result.Succeeded || result.Data is null)
        {
            _authCookies.ClearAuthCookies(Response);
            return BadRequest(new ApiErrorResponse
            {
                Message = result.Errors.FirstOrDefault() ?? "The request could not be completed.",
                ErrorCode = "business_error",
                TraceId = HttpContext.TraceIdentifier,
                CorrelationId = HttpContext.Items["CorrelationId"]?.ToString(),
                Errors = result.Errors.Count > 0
                    ? new Dictionary<string, string[]> { ["General"] = result.Errors.ToArray() }
                    : null
            });
        }

        _authCookies.SetAuthCookies(Response, result.Data.Tokens);
        return Ok(AuthSessionResponse.From(result.Data));
    }
}
