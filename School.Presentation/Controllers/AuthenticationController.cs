using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using School.Services.Abstraction;
using School.Shared.CommonResponses;
using School.Shared.DTOs.IdentityDTOs;

namespace School.Presentation.Controllers;


public class AuthenticationController : ApiBaseController
{
    private readonly IAuthenticationService _authenticationService;
    private const string AccessTokenCookieName = "access_token";


    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }
    private static CookieOptions AccessTokenCookieOptions(
        DateTimeOffset expiresAt)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax, //None
            Path = "/",
            Expires = expiresAt,
            IsEssential = true
        };
    }

    [HttpGet("csrf-token")]
    [AllowAnonymous]
    public IActionResult GetCsrfToken([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("RegisterPolicy")]
    public async Task<ActionResult<AuthenticationUserDTO>> Register(
    RegisterDTO registerDTO)
    {
        var result = await _authenticationService.RegisterAsync(registerDTO);

        if (result.IsFailure)
        {
            return HandleResult(Result<AuthenticationUserDTO>.Fail(result.Errors.ToList()));
        }

        var registerResult = result.Value;

        var expiresAt = DateTimeOffset.UtcNow.AddHours(2);

        Response.Cookies.Append(
            AccessTokenCookieName,
            registerResult.Token,
            AccessTokenCookieOptions(expiresAt));

        return Ok(registerResult.User);
    }


    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("LoginPolicy")]
    public async Task<ActionResult<AuthenticationUserDTO>> Login(LoginDTO loginDTO)
    {
        var result = await _authenticationService.LoginAsync(loginDTO);

        if (result.IsFailure)
        {

            return HandleResult(Result<AuthenticationUserDTO>.Fail(result.Errors.ToList()));
        }

        var loginResult = result.Value;

        var expiresAt = DateTimeOffset.UtcNow.AddHours(2);

        Response.Cookies.Append(
            AccessTokenCookieName,
            loginResult.Token,
            AccessTokenCookieOptions(expiresAt));

        return Ok(loginResult.User);
    }

    //[HttpPost("Logout")]
    //public IActionResult Logout()
    //{
    //    Response.Cookies.Delete("access_token");
    //    return Ok();
    //}

    [HttpPost("Logout")]
    [AllowAnonymous]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(
            AccessTokenCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

        return Ok();
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet("AccountExists")]
    [EnableRateLimiting("GeneralApiPolicy")]
    public async Task<ActionResult<bool>> CheckEmail(string email)
    {
        var Result = await _authenticationService.CheckAccAsync(email);

        return Ok(Result);
    }

    [Authorize]
    [HttpGet("CurrentUser")]
    [EnableRateLimiting("GeneralApiPolicy")]
    public async Task<ActionResult<AuthenticationUserDTO>> GetCurrentUser()
    {
        var nationalId = GetNationalIdFromToken();

        if (string.IsNullOrWhiteSpace(nationalId))
        {
            return Unauthorized();
        }

        var result =
            await _authenticationService
                .GetUserByNationalIdAsync(nationalId);

        return HandleResult(result);
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet("ByNationalId/{nationalId}")]
    [ProducesResponseType<AuthenticationUserDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthenticationUserDTO>> GetUserByNationalId(string nationalId)
    {
        var result = await _authenticationService.GetUserByNationalIdAsync(nationalId);
        return HandleResult(result);
    }


}
