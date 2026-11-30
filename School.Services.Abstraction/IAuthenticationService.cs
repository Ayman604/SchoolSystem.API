using School.Shared.CommonResponses;
using School.Shared.DTOs.IdentityDTOs;

namespace School.Services.Abstraction
{
    public interface IAuthenticationService
    {
        //Login
        //Email,Password=>Token,DisplayName,Email
        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);

        //Register
        //Email,Password,DisplayName,UserName,PhoneNumber=>Token,DisplayName,Email

        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);

        //Task<Result<bool>> LogoutAsync(string userId);

        //Task<Result<AuthenticationResponseDTO>> RefreshTokenAsync(RefreshTokenDTO dto);

        //Task<Result> ForgotPasswordAsync(ForgotPasswordDTO dto);
        //Task<Result> VerifyResetPasswordOtpAsync(VerifyOtpDTO dto);
        //Task<Result> ResetPasswordAsync(ResetPasswordDTO dto);
        //Task<Result> ChangePasswordAsync(string userId, ChangePasswordDTO dto);
        //Task<Result> DeleteAccountAsync(string userId, DeleteAccountDTO dto);
        //Task<Result> VerifyEmailAsync(VerifyEmailDTO dto);
        //Task<bool> CheckEmailAsync(string email);
        //Task<Result<UserDTO>> GetUserByEmailAsync(string email);
    }
}
