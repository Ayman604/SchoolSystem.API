using School.Shared.CommonResponses;
using School.Shared.DTOs.IdentityDTOs;

namespace School.Services.Abstraction
{
    public interface IAuthenticationService
    {
        Task<Result<AuthenticationResponseDTO>> LoginAsync(LoginDTO loginDTO);
        Task<Result<AuthenticationResponseDTO>> RegisterAsync(RegisterDTO registerDTO);
        Task<Result<AuthenticationResponseDTO>> RefreshTokenAsync(RefreshTokenDTO dto);
        Task<Result> LogoutAsync(string userId, string refreshToken);
        Task<Result> ForgotPasswordAsync(ForgotPasswordDTO dto);
        Task<Result> VerifyResetPasswordOtpAsync(VerifyOtpDTO dto);
        Task<Result> ResetPasswordAsync(ResetPasswordDTO dto);
        Task<Result> ChangePasswordAsync(string userId, ChangePasswordDTO dto);
        Task<Result> DeleteAccountAsync(string userId, DeleteAccountDTO dto);
        Task<Result> VerifyEmailAsync(VerifyEmailDTO dto);
        Task<bool> CheckEmailAsync(string email);
        Task<Result<UserDTO>> GetUserByEmailAsync(string email);
    }
}
