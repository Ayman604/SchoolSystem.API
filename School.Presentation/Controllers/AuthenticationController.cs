using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Services.Abstraction;
using School.Shared.DTOs.IdentityDTOs;

namespace School.Presentation.Controllers;

public sealed class AuthenticationController(IAuthenticationService service) : ApiBaseController
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthenticationResponseDTO>> Register(RegisterDTO dto) => HandleResult(await service.RegisterAsync(dto));

    [HttpPost("login")]
    public async Task<ActionResult<AuthenticationResponseDTO>> Login(LoginDTO dto) => HandleResult(await service.LoginAsync(dto));

    [HttpPost("refresh-token")]
    public async Task<ActionResult<AuthenticationResponseDTO>> RefreshToken(RefreshTokenDTO dto) => HandleResult(await service.RefreshTokenAsync(dto));

    [Authorize, HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenDTO dto) => HandleResult(await service.LogoutAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto.RefreshToken));

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDTO dto) => HandleResult(await service.ForgotPasswordAsync(dto));

    [HttpPost("verify-reset-otp")]
    public async Task<IActionResult> VerifyResetOtp(VerifyOtpDTO dto) => HandleResult(await service.VerifyResetPasswordOtpAsync(dto));

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDTO dto) => HandleResult(await service.ResetPasswordAsync(dto));

    [Authorize, HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto) => HandleResult(await service.ChangePasswordAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto));

    [Authorize, HttpDelete("delete-account")]
    public async Task<IActionResult> DeleteAccount(DeleteAccountDTO dto) => HandleResult(await service.DeleteAccountAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, dto));

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailDTO dto) => HandleResult(await service.VerifyEmailAsync(dto));
}
