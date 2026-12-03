using School.Shared.CommonResponses;
using School.Shared.DTOs.IdentityDTOs;

namespace School.Services.Abstraction
{
    public interface IAuthenticationService
    {
        //Login
        //Email,Password=>Token,DisplayName,Email
        Task<Result<AuthenticationLoginResultDTO>> LoginAsync(
     LoginDTO loginDTO);

        //Register
        //Email,Password,DisplayName,UserName,PhoneNumber=>Token,DisplayName,Email

        Task<Result<AuthenticationLoginResultDTO>> RegisterAsync(RegisterDTO registerDTO);

        //CheckEmail
        //Email=>bool

        Task<bool> CheckAccAsync(string ID);

        //GetUserByEmail

        //Email=>UserDTO [Email-DisplayName-Token]
        //=> Not Found Error

        Task<Result<AuthenticationUserDTO>> GetUserByEmailAsync(string email);

        Task<Result<AuthenticationUserDTO>> GetUserByNationalIdAsync(string nationalId);


        //Task<Result> ForgotPasswordAsync(ForgotPasswordDTO dto);
        //Task<Result> VerifyResetPasswordOtpAsync(VerifyOtpDTO dto);
        //Task<Result> ResetPasswordAsync(ResetPasswordDTO dto);
        //Task<Result> ChangePasswordAsync(string userId, ChangePasswordDTO dto);
        //Task<Result> DeleteAccountAsync(string userId, DeleteAccountDTO dto);
        //Task<bool> CheckEmailAsync(string email);
        //Task<Result<UserDTO>> GetUserByEmailAsync(string email);
    }
}
