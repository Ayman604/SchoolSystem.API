using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    [Authorize(Roles = "SuperAdmin")]
    [HttpGet("AccountlExists")]
    public async Task<ActionResult<bool>> CheckEmail(string email)
    {
        var Result = await _authenticationService.CheckAccAsync(email);

        return Ok(Result);
    }
    [Authorize]
    [HttpGet("CurrentUser")]
    public async Task<ActionResult<UserDTO>> GetCurrentUser()
    {
        var email = GetEmailFromToken();

        var Result = await _authenticationService.GetUserByEmailAsync(email!);

        return HandleResult(Result);
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet("ByNationalId/{nationalId}")]
    [ProducesResponseType<UserDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDTO>> GetUserByNationalId(string nationalId)
    {
        var result = await _authenticationService.GetUserByNationalIdAsync(nationalId);
        return HandleResult(result);
    }




    //[HttpPost("forgot-password")]
    //public async Task<IActionResult> ForgotPassword(ForgotPasswordDTO dto) =>
    //    HandleResult(await _authenticationService.ForgotPasswordAsync(dto));

    //[HttpPost("verify-reset-otp")]
    //public async Task<IActionResult> VerifyResetOtp(VerifyOtpDTO dto) =>
    //    HandleResult(await _authenticationService.VerifyResetPasswordOtpAsync(dto));

    //[HttpPost("reset-password")]
    //public async Task<IActionResult> ResetPassword(ResetPasswordDTO dto) =>
    //    HandleResult(await _authenticationService.ResetPasswordAsync(dto));

    //[Authorize, HttpPut("change-password")]
    //public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto) =>
    //    HandleResult(await _authenticationService.ChangePasswordAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto));

    //[Authorize, HttpDelete("delete-account")]
    //public async Task<IActionResult> DeleteAccount(DeleteAccountDTO dto) =>
    //    HandleResult(await _authenticationService.DeleteAccountAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto));

    #region Secondary 
    //private static CookieOptions CookieOptions() => new()
    //{
    //    HttpOnly = true,
    //    Secure = true,
    //    SameSite = SameSiteMode.Lax,
    //    Expires = DateTime.UtcNow.AddDays(7),
    //    Path = "/api/Authentication"
    //};

    #endregion

}
