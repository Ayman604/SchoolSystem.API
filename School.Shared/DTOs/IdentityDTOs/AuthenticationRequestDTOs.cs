using System.ComponentModel.DataAnnotations;

namespace School.Shared.DTOs.IdentityDTOs;

public record RefreshTokenDTO([Required] string RefreshToken);
public record ForgotPasswordDTO([Required, EmailAddress] string Email);
public record VerifyOtpDTO([Required, EmailAddress] string Email, [Required, StringLength(6, MinimumLength = 6)] string Otp);
public record ResetPasswordDTO([Required, EmailAddress] string Email, [Required] string Otp, [Required, MinLength(8)] string NewPassword, [Required] string ConfirmPassword);
public record ChangePasswordDTO([Required] string CurrentPassword, [Required, MinLength(8)] string NewPassword, [Required] string ConfirmPassword);
public record DeleteAccountDTO([Required] string Password);
public record VerifyEmailDTO([Required, EmailAddress] string Email, [Required] string Token);
