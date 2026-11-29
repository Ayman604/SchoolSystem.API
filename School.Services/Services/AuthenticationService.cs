using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using School.Domain.Entities.IdentityModule;
using School.Services.Abstraction;
using School.Shared.CommonResponses;
using School.Shared.DTOs.IdentityDTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace School.Services.Services;

public sealed class AuthenticationService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IConfiguration configuration,
    IEmailService emailService) : IAuthenticationService
{
    public async Task<Result<AuthenticationResponseDTO>> RegisterAsync(RegisterDTO dto)
    {
        if (dto.Password != dto.ConfirmPassword) return Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين.");
        if (await userManager.FindByNameAsync(dto.UserName) is not null)
            return Error.Validation("Identity.UsernameExists", "اسم المستخدم مستخدم بالفعل.");
        if (await userManager.Users.AnyAsync(x => x.NationalID == dto.NationalID))
            return Error.Validation("Identity.NationalIdExists", "رقم الهوية أو الإقامة مستخدم بالفعل.");
        if (await userManager.FindByEmailAsync(dto.Email) is not null)
            return Error.Validation("Identity.EmailExists", "البريد الإلكتروني مستخدم بالفعل.");

        var user = new ApplicationUser { NationalID = dto.NationalID, DisplayName = dto.DisplayName, UserName = dto.UserName, Email = dto.Email, PhoneNumber = dto.PhoneNumber };
        var created = await userManager.CreateAsync(user, dto.Password);
        if (!created.Succeeded) return (Result<AuthenticationResponseDTO>)IdentityErrors(created);

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        await emailService.SendAsync(dto.Email, "تأكيد البريد الإلكتروني", $"رمز تأكيد البريد: {token}");
        return await CreateResponseAsync(user);
    }

    public async Task<Result<AuthenticationResponseDTO>> LoginAsync(LoginDTO dto)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(x => x.NationalID == dto.NationalID);
        if (user is null || user.IsDeleted) return Error.InvalidCredentials();
        var valid = await signInManager.CheckPasswordSignInAsync(user, dto.Password, true);
        if (!valid.Succeeded) return Error.InvalidCredentials();
        return await CreateResponseAsync(user);
    }

    public async Task<Result<AuthenticationResponseDTO>> RefreshTokenAsync(RefreshTokenDTO dto)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(x => x.RefreshToken == dto.RefreshToken);
        if (user is null || user.IsDeleted || user.RefreshTokenExpiryTime <= DateTime.UtcNow) return Error.InvalidCredentials();
        return await CreateResponseAsync(user);
    }

    public async Task<Result> LogoutAsync(string userId, string refreshToken)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null || user.RefreshToken != refreshToken) return Result.Fail(Error.InvalidCredentials());
        user.RefreshToken = null; user.RefreshTokenExpiryTime = null;
        return await UpdateAsync(user);
    }

    public async Task<Result> ForgotPasswordAsync(ForgotPasswordDTO dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || user.IsDeleted) return Result.OK();
        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        user.PasswordResetOtpHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
        user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(10); user.PasswordResetOtpAttempts = 0; user.PasswordResetOtpUsed = false;
        var result = await UpdateAsync(user); if (result.IsFailure) return result;
        await emailService.SendAsync(dto.Email, "استرجاع كلمة المرور", $"رمز استرجاع كلمة المرور: {otp}");
        return Result.OK();
    }

    public async Task<Result> VerifyResetPasswordOtpAsync(VerifyOtpDTO dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || !IsValidOtp(user, dto.Otp))
            return Result.Fail(Error.InvalidCredentials("Identity.InvalidOtp", "رمز التحقق غير صحيح أو منتهي."));
        return Result.OK();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordDTO dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            return Result.Fail(Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين."));
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || !IsValidOtp(user, dto.Otp))
            return Result.Fail(Error.InvalidCredentials("Identity.InvalidOtp", "رمز التحقق غير صحيح أو منتهي."));
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, dto.NewPassword);
        if (!result.Succeeded) return IdentityErrors(result);
        user.PasswordResetOtpUsed = true; user.RefreshToken = null; user.RefreshTokenExpiryTime = null;
        return await UpdateAsync(user);
    }

    public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordDTO dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            return Result.Fail(Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين."));
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return Result.Fail(Error.NotFound());
        var result = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
            return IdentityErrors(result);
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        return await UpdateAsync(user);
    }

    public async Task<Result> DeleteAccountAsync(string userId, DeleteAccountDTO dto)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return Result.Fail(Error.NotFound());
        if (!(await signInManager.CheckPasswordSignInAsync(user, dto.Password, false)).Succeeded)
            return Result.Fail(Error.InvalidCredentials());
        user.IsDeleted = true; user.DeletedAt = DateTime.UtcNow; user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        return await UpdateAsync(user);
    }

    public async Task<Result> VerifyEmailAsync(VerifyEmailDTO dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null)
            return Result.Fail(Error.NotFound());
        var result = await userManager.ConfirmEmailAsync(user, dto.Token);
        return result.Succeeded ? Result.OK() : IdentityErrors(result);
    }

    public async Task<bool> CheckEmailAsync(string email)
        => await userManager.Users.AnyAsync(x => x.Email == email);
    public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user is null ? Error.NotFound() : new UserDTO(user.NationalID, user.DisplayName, user.Email!);
    }

    private async Task<AuthenticationResponseDTO> CreateResponseAsync(ApplicationUser user)
    {
        var minutes = configuration.GetValue("Jwt:AccessTokenMinutes", 15);
        var expires = DateTime.UtcNow.AddMinutes(minutes);
        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Name, user.UserName ?? "")
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var token = new JwtSecurityToken(configuration["Jwt:Issuer"],
            configuration["Jwt:Audience"],
            claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        user.RefreshToken = refresh; user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(configuration.GetValue("Jwt:RefreshTokenDays", 7));
        await userManager.UpdateAsync(user);
        return new AuthenticationResponseDTO(new UserDTO(user.NationalID, user.DisplayName, user.Email!),
            new JwtSecurityTokenHandler().WriteToken(token), refresh, expires);
    }
    private static bool IsValidOtp(ApplicationUser user, string otp) =>
        !user.PasswordResetOtpUsed && user.PasswordResetOtpExpiry > DateTime.UtcNow && user.PasswordResetOtpAttempts < 5 && user.PasswordResetOtpHash == Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
    private async Task<Result> UpdateAsync(ApplicationUser user)
    {
        var r = await userManager.UpdateAsync(user);
        return r.Succeeded ? Result.OK() : IdentityErrors(r);
    }
    private static Result IdentityErrors(IdentityResult r)
        => Result.Fail(Error.Validation("Identity.Validation", string.Join("; ", r.Errors.Select(x => x.Description))));

    //private static Error IdentityErrors(IdentityResult result)
    //{
    //    return Error.Validation(
    //        "Identity.Validation",
    //        string.Join("; ", result.Errors.Select(x => x.Description)));
    //}
}
