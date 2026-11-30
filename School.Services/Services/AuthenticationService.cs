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
using System.Text;
using System.Security.Cryptography;

namespace School.Services.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public AuthenticationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration,
        IEmailService emailService
     )
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _emailService = emailService;
    }
    #region Essensial 
    public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO dto)
    {
        if (dto.Password != dto.ConfirmPassword)
            return Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين.");
        if (await _userManager.Users.AnyAsync(x => x.NationalID == dto.NationalID))
            return Error.Validation("Identity.NationalIdExists", "رقم الهوية أو الإقامة مستخدم بالفعل.");


        var user = new ApplicationUser
        {
            NationalID = dto.NationalID,
            DisplayName = dto.DisplayName,
            UserName = dto.UserName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber

        };
        var created = await _userManager.CreateAsync(user, dto.Password);
        if (!created.Succeeded)
            return created
                .Errors.Select(E => Error.Validation(E.Code, E.Description))
                .ToList();

        //var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        //await _emailService.SendAsync(dto.Email, "تأكيد البريد الإلكتروني", $"رمز تأكيد البريد: {token}");
        //return await CreateResponseAsync(user);
        var token = await CreateTokenAsync(user);
        return new UserDTO(user.Email!, user.DisplayName, token);
    }

    public async Task<Result<UserDTO>> LoginAsync(LoginDTO dto)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.NationalID == dto.NationalID);
        if (user is null || user.IsDeleted)
            return Error.InvalidCredentials("User.InvalidCredentials");
        var valid = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, true);
        if (valid.IsLockedOut)
            return Error.Faliure("User.LockedOut", "Account is temporarily locked due to failed login attempts. Try again later or contact support.");

        if (!valid.Succeeded) return Error.InvalidCredentials();

        var token = await CreateTokenAsync(user);
        return new UserDTO(user.NationalID, user.DisplayName, token);
    }

    private async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        //Token [Issuer,Audience,claims,expires,signinCredentials]

        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Name, user.UserName!),
        };

        var roles = await _userManager.GetRolesAsync(user);

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var secretkey = _configuration["JwtOptions:Secretkey"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretkey));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtOptions:Issuer"],  // Registered Claim
            audience: _configuration["JwtOptions:Audience"], // Registered Claim
            expires: DateTime.UtcNow.AddHours(1), //Registered Claim
            claims: claims, //Private Claim
            signingCredentials: cred // used in Signeture
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    #endregion

    public async Task<Result> ForgotPasswordAsync(ForgotPasswordDTO dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || user.IsDeleted) return Result.OK();

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        user.PasswordResetOtpHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
        user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(10);
        user.PasswordResetOtpAttempts = 0;
        user.PasswordResetOtpUsed = false;

        var update = await _userManager.UpdateAsync(user);
        if (!update.Succeeded) return IdentityErrors(update);

        await _emailService.SendAsync(dto.Email, "استرجاع كلمة المرور", $"رمز استرجاع كلمة المرور: {otp}");
        return Result.OK();
    }

    public async Task<Result> VerifyResetPasswordOtpAsync(VerifyOtpDTO dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !IsValidOtp(user, dto.Otp))
            return Result.Fail(Error.InvalidCredentials("Identity.InvalidOtp", "رمز التحقق غير صحيح أو منتهي."));

        return Result.OK();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordDTO dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            return Result.Fail(Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين."));

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !IsValidOtp(user, dto.Otp))
            return Result.Fail(Error.InvalidCredentials("Identity.InvalidOtp", "رمز التحقق غير صحيح أو منتهي."));

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);
        if (!result.Succeeded) return IdentityErrors(result);

        user.PasswordResetOtpUsed = true;
        user.PasswordResetOtpHash = null;
        user.PasswordResetOtpExpiry = null;
        user.SecurityStamp = Guid.NewGuid().ToString();
        return await UpdateAsync(user);
    }

    public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordDTO dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            return Result.Fail(Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين."));

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || user.IsDeleted) return Result.Fail(Error.NotFound());

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded) return IdentityErrors(result);

        user.SecurityStamp = Guid.NewGuid().ToString();
        return await UpdateAsync(user);
    }

    public async Task<Result> DeleteAccountAsync(string userId, DeleteAccountDTO dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || user.IsDeleted) return Result.Fail(Error.NotFound());

        if (!(await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false)).Succeeded)
            return Result.Fail(Error.InvalidCredentials());

        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.SecurityStamp = Guid.NewGuid().ToString();
        return await UpdateAsync(user);
    }

    public async Task<bool> CheckEmailAsync(string email) =>
        await _userManager.Users.AnyAsync(x => x.Email == email && !x.IsDeleted);

    public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user is null || user.IsDeleted
            ? Error.NotFound()
            : new UserDTO(user.NationalID, user.DisplayName, string.Empty);
    }

    //public async Task<Result<AuthenticationResponseDTO>> RefreshTokenAsync(RefreshTokenDTO dto)
    //{
    //    var user = await _userManager.Users.FirstOrDefaultAsync(x => x.RefreshToken == dto.RefreshToken);
    //    if (user is null || user.IsDeleted || user.RefreshTokenExpiryTime <= DateTime.UtcNow) return Error.InvalidCredentials();
    //    return await CreateResponseAsync(user);
    //}

    //public async Task<Result> LogoutAsync(string refreshToken)
    //{
    //    var user = await _userManager.Users.FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
    //    if (user is null || user.RefreshToken != refreshToken) return Result.Fail(Error.InvalidCredentials());
    //    user.RefreshToken = null; user.RefreshTokenExpiryTime = null;
    //    return await UpdateAsync(user);
    //}
    #region Secondary  
    //public async Task<Result> ForgotPasswordAsync(ForgotPasswordDTO dto)
    //{
    //    var user = await _userManager.FindByEmailAsync(dto.Email);
    //    if (user is null || user.IsDeleted) return Result.OK();
    //    var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
    //    user.PasswordResetOtpHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
    //    user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(10); user.PasswordResetOtpAttempts = 0; user.PasswordResetOtpUsed = false;
    //    var result = await UpdateAsync(user); if (result.IsFailure) return result;
    //    await _emailService.SendAsync(dto.Email, "استرجاع كلمة المرور", $"رمز استرجاع كلمة المرور: {otp}");
    //    return Result.OK();
    //}

    //public async Task<Result> VerifyResetPasswordOtpAsync(VerifyOtpDTO dto)
    //{
    //    var user = await _userManager.FindByEmailAsync(dto.Email);
    //    if (user is null || !IsValidOtp(user, dto.Otp))
    //        return Result.Fail(Error.InvalidCredentials("Identity.InvalidOtp", "رمز التحقق غير صحيح أو منتهي."));
    //    return Result.OK();
    //}

    //public async Task<Result> ResetPasswordAsync(ResetPasswordDTO dto)
    //{
    //    if (dto.NewPassword != dto.ConfirmPassword)
    //        return Result.Fail(Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين."));
    //    var user = await _userManager.FindByEmailAsync(dto.Email);
    //    if (user is null || !IsValidOtp(user, dto.Otp))
    //        return Result.Fail(Error.InvalidCredentials("Identity.InvalidOtp", "رمز التحقق غير صحيح أو منتهي."));
    //    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
    //    var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
    //    if (!result.Succeeded) return IdentityErrors(result);
    //    user.PasswordResetOtpUsed = true; user.RefreshToken = null; user.RefreshTokenExpiryTime = null;
    //    return await UpdateAsync(user);
    //}

    //public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordDTO dto)
    //{
    //    if (dto.NewPassword != dto.ConfirmPassword)
    //        return Result.Fail(Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين."));
    //    var user = await _userManager.FindByIdAsync(userId);
    //    if (user is null)
    //        return Result.Fail(Error.NotFound());
    //    var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
    //    if (!result.Succeeded)
    //        return IdentityErrors(result);
    //    user.RefreshToken = null;
    //    user.RefreshTokenExpiryTime = null;
    //    return await UpdateAsync(user);
    //}

    //public async Task<Result> DeleteAccountAsync(string userId, DeleteAccountDTO dto)
    //{
    //    var user = await _userManager.FindByIdAsync(userId);
    //    if (user is null)
    //        return Result.Fail(Error.NotFound());
    //    if (!(await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false)).Succeeded)
    //        return Result.Fail(Error.InvalidCredentials());
    //    user.IsDeleted = true; user.DeletedAt = DateTime.UtcNow; user.RefreshToken = null;
    //    user.RefreshTokenExpiryTime = null;
    //    return await UpdateAsync(user);
    //}

    //public async Task<Result> VerifyEmailAsync(VerifyEmailDTO dto)
    //{
    //    var user = await _userManager.FindByEmailAsync(dto.Email);
    //    if (user is null)
    //        return Result.Fail(Error.NotFound());
    //    var result = await _userManager.ConfirmEmailAsync(user, dto.Token);
    //    return result.Succeeded ? Result.OK() : IdentityErrors(result);
    //}

    //public async Task<bool> CheckEmailAsync(string email)
    //    => await _userManager.Users.AnyAsync(x => x.Email == email);
    //public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
    //{
    //    var user = await _userManager.FindByEmailAsync(email);
    //    return user is null ? Error.NotFound() : new UserDTO(user.NationalID, user.DisplayName, user.Email!);
    //}
    #endregion

    private static bool IsValidOtp(ApplicationUser user, string otp) =>
        !user.PasswordResetOtpUsed &&
        user.PasswordResetOtpExpiry > DateTime.UtcNow &&
        user.PasswordResetOtpAttempts < 5 &&
        user.PasswordResetOtpHash == Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));

    private async Task<Result> UpdateAsync(ApplicationUser user)
    {
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded ? Result.OK() : IdentityErrors(result);
    }

    private static Result IdentityErrors(IdentityResult result) =>
        Result.Fail(Error.Validation("Identity.Validation", string.Join("; ", result.Errors.Select(x => x.Description))));

    #region Privates 
    //private async Task<AuthenticationResponseDTO> CreateResponseAsync(ApplicationUser user)
    //{
    //    var minutes = _configuration.GetValue("Jwt:AccessTokenMinutes", 15);
    //    var expires = DateTime.UtcNow.AddMinutes(minutes);
    //    var roles = await _userManager.GetRolesAsync(user);
    //    var claims = new List<Claim> {
    //        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
    //        new Claim(ClaimTypes.NameIdentifier, user.Id),
    //        new Claim(ClaimTypes.Email, user.Email ?? ""),
    //        new Claim(ClaimTypes.Name, user.UserName ?? "")
    //    };
    //    claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
    //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
    //    var token = new JwtSecurityToken(_configuration["Jwt:Issuer"],
    //        _configuration["Jwt:Audience"],
    //        claims,
    //        expires: expires,
    //        signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

    //    var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    //    user.RefreshToken = refresh; user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_configuration.GetValue("Jwt:RefreshTokenDays", 7));
    //    await _userManager.UpdateAsync(user);
    //    return new AuthenticationResponseDTO(new UserDTO(user.NationalID, user.DisplayName, user.Email!),
    //        new JwtSecurityTokenHandler().WriteToken(token), refresh, expires);
    //}
    //private static bool IsValidOtp(ApplicationUser user, string otp) =>
    //    !user.PasswordResetOtpUsed && user.PasswordResetOtpExpiry > DateTime.UtcNow && user.PasswordResetOtpAttempts < 5 && user.PasswordResetOtpHash == Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
    //private async Task<Result> UpdateAsync(ApplicationUser user)
    //{
    //    var r = await _userManager.UpdateAsync(user);
    //    return r.Succeeded ? Result.OK() : IdentityErrors(r);
    //}
    //private static Result IdentityErrors(IdentityResult r)
    //    => Result.Fail(Error.Validation("Identity.Validation", string.Join("; ", r.Errors.Select(x => x.Description))));
    #endregion
    //private static Error IdentityErrors(IdentityResult result)
    //{
    //    return Error.Validation(
    //        "Identity.Validation",
    //        string.Join("; ", result.Errors.Select(x => x.Description)));
    //}
}
