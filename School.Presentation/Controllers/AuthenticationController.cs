using Microsoft.AspNetCore.Mvc;
using School.Services.Abstraction;
using School.Shared.DTOs.IdentityDTOs;

namespace School.Presentation.Controllers;

public class AuthenticationController : ApiBaseController
{
    private readonly IAuthenticationService _authenticationService;
    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }
    [HttpPost("register")]
    public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
    {
        var result = await _authenticationService.RegisterAsync(registerDTO);

        return HandleResult(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
    {
        var result = await _authenticationService.LoginAsync(loginDTO);

        return HandleResult(result);
    }

    //[HttpPost("refresh-token")]
    //public async Task<ActionResult<AuthenticationResponseDTO>> RefreshToken() => HandleAuthenticationResult(await _authenticationService.RefreshTokenAsync(new RefreshTokenDTO(Request.Cookies[RefreshTokenCookieName])));

    //[HttpPost("logout")]
    //public async Task<IActionResult> Logout()
    //{
    //    var result = await _authenticationService.LogoutAsync(Request.Cookies[RefreshTokenCookieName]!);
    //    if (result.IsSuccess) Response.Cookies.Delete(RefreshTokenCookieName, CookieOptions());
    //    return HandleResult(result);
    //}

    //private const string RefreshTokenCookieName = "refreshToken";


    //private ActionResult<AuthenticationResponseDTO> HandleAuthenticationResult(Result<AuthenticationResponseDTO> result)
    //{
    //    if (result.IsSuccess)
    //        Response.Cookies.Append(RefreshTokenCookieName, result.Value.RefreshToken, CookieOptions());
    //    return HandleResult(result);
    //}
    #region Secondary 
    //private static CookieOptions CookieOptions() => new()
    //{
    //    HttpOnly = true,
    //    Secure = true,
    //    SameSite = SameSiteMode.Lax,
    //    Expires = DateTime.UtcNow.AddDays(7),
    //    Path = "/api/Authentication"
    //};

    //[HttpPost("forgot-password")]
    //public async Task<IActionResult> ForgotPassword(ForgotPasswordDTO dto) => HandleResult(await _authenticationService.ForgotPasswordAsync(dto));

    //[HttpPost("verify-reset-otp")]
    //public async Task<IActionResult> VerifyResetOtp(VerifyOtpDTO dto) => HandleResult(await _authenticationService.VerifyResetPasswordOtpAsync(dto));

    //[HttpPost("reset-password")]
    //public async Task<IActionResult> ResetPassword(ResetPasswordDTO dto) => HandleResult(await _authenticationService.ResetPasswordAsync(dto));

    //[Authorize, HttpPut("change-password")]
    //public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto) => HandleResult(await _authenticationService.ChangePasswordAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto));

    //[Authorize, HttpDelete("delete-account")]
    //public async Task<IActionResult> DeleteAccount(DeleteAccountDTO dto) => HandleResult(await _authenticationService.DeleteAccountAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto));

    //[HttpPost("verify-email")]
    //public async Task<IActionResult> VerifyEmail(VerifyEmailDTO dto) => HandleResult(await _authenticationService.VerifyEmailAsync(dto));
    #endregion

}
