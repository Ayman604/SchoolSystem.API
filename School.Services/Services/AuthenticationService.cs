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
    public async Task<Result<AuthenticationLoginResultDTO>> RegisterAsync(RegisterDTO dto)
    {
        if (dto.Password != dto.ConfirmPassword)
        {
            return Error.Validation(
                "Identity.PasswordMismatch",
                "كلمتا المرور غير متطابقتين.");
        }

        if (await _userManager.Users.AnyAsync(
            x => x.NationalID == dto.NationalID))
        {
            return Error.Validation(
                "Identity.NationalIdExists",
                "رقم الهوية أو الإقامة مستخدم بالفعل.");
        }

        var user = new ApplicationUser
        {
            NationalID = dto.NationalID,
            DisplayName = dto.DisplayName,
            UserName = dto.UserName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };

        var created =
            await _userManager.CreateAsync(
                user,
                dto.Password);

        if (!created.Succeeded)
        {
            return created.Errors
                .Select(error =>
                    Error.Validation(
                        error.Code,
                        error.Description))
                .ToList();
        }

        var roles =
            await _userManager.GetRolesAsync(user);

        var token =
            await CreateTokenAsync(user);

        var userResponse =
            new AuthenticationUserDTO(
                user.NationalID,
                user.DisplayName,
                roles);

        var result =
            new AuthenticationLoginResultDTO(
                userResponse,
                token);

        return result;
    }
    //public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO dto)
    //{
    //    if (dto.Password != dto.ConfirmPassword)
    //        return Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين.");
    //    if (await _userManager.Users.AnyAsync(x => x.NationalID == dto.NationalID))
    //        return Error.Validation("Identity.NationalIdExists", "رقم الهوية أو الإقامة مستخدم بالفعل.");


    //    var user = new ApplicationUser
    //    {
    //        NationalID = dto.NationalID,
    //        DisplayName = dto.DisplayName,
    //        UserName = dto.UserName,
    //        Email = dto.Email,
    //        PhoneNumber = dto.PhoneNumber

    //    };
    //    var created = await _userManager.CreateAsync(user, dto.Password);
    //    if (!created.Succeeded)
    //        return created
    //            .Errors.Select(E => Error.Validation(E.Code, E.Description))
    //            .ToList();

    //    //var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
    //    //await _emailService.SendAsync(dto.Email, "تأكيد البريد الإلكتروني", $"رمز تأكيد البريد: {token}");
    //    //return await CreateResponseAsync(user);
    //    var token = await CreateTokenAsync(user);
    //    return new UserDTO(user.NationalID, user.DisplayName, token);
    //}

    //public async Task<Result<UserDTO>> LoginAsync(LoginDTO dto)
    //{
    //    var user = await _userManager.Users.FirstOrDefaultAsync(x => x.NationalID == dto.NationalID);
    //    if (user is null || user.IsDeleted)
    //        return Error.InvalidCredentials("User.InvalidCredentials");
    //    var valid = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, true);
    //    if (valid.IsLockedOut)
    //        return Error.Faliure("User.LockedOut", "Account is temporarily locked due to failed login attempts. Try again later or contact support.");

    //    if (!valid.Succeeded) return Error.InvalidCredentials();

    //    var token = await CreateTokenAsync(user);
    //    return new UserDTO(user.NationalID, user.DisplayName, token);
    //}
    public async Task<Result<AuthenticationLoginResultDTO>> LoginAsync(
    LoginDTO dto)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(x =>
                x.NationalID == dto.NationalID);

        if (user is null || user.IsDeleted)
        {
            return Error.InvalidCredentials(
                "User.InvalidCredentials");
        }

        var valid =
            await _signInManager.CheckPasswordSignInAsync(
                user,
                dto.Password,
                true);

        if (valid.IsLockedOut)
        {
            return Error.Faliure(
                "User.LockedOut",
                "Account is temporarily locked.");
        }

        if (!valid.Succeeded)
        {
            return Error.InvalidCredentials();
        }

        var roles = await _userManager.GetRolesAsync(user);

        var token = await CreateTokenAsync(user);

        var userResponse = new AuthenticationUserDTO(
            user.NationalID,
            user.DisplayName,
            roles);

        var result = new AuthenticationLoginResultDTO(
            userResponse,
            token);

        return result;
    }
    public async Task<bool> CheckAccAsync(string ID) =>
   await _userManager.Users.AnyAsync(x => x.NationalID == ID && !x.IsDeleted);

    public async Task<Result<AuthenticationUserDTO>> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        var roles = await _userManager.GetRolesAsync(user!);
        return user is null || user.IsDeleted
            ? Error.NotFound()
            : new AuthenticationUserDTO(user.NationalID, user.DisplayName, roles);
    }

    public async Task<Result<AuthenticationUserDTO>> GetUserByNationalIdAsync(string nationalId)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.NationalID == nationalId && !u.IsDeleted);
        var roles = await _userManager.GetRolesAsync(user!);
        return user is null
            ? Error.NotFound()
            : new AuthenticationUserDTO(user.NationalID, user.DisplayName, roles);
    }

    private async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        //Token [Issuer,Audience,claims,expires,signinCredentials]

        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim("NationalID", user.NationalID),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Name, user.UserName ?? string.Empty),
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
            expires: DateTime.UtcNow.AddHours(2), //Registered Claim
            claims: claims, //Private Claim
            signingCredentials: cred // used in Signeture
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    #endregion




    #region Secondary
    //public async Task<Result> ForgotPasswordAsync(ForgotPasswordDTO dto)
    //{
    //    var user = await _userManager.FindByEmailAsync(dto.Email);
    //    if (user is null || user.IsDeleted) return Result.OK();

    //    var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
    //    user.PasswordResetOtpHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
    //    user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(10);
    //    user.PasswordResetOtpAttempts = 0;
    //    user.PasswordResetOtpUsed = false;

    //    var update = await _userManager.UpdateAsync(user);
    //    if (!update.Succeeded) return IdentityErrors(update);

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

    //    var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
    //    var result = await _userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);
    //    if (!result.Succeeded) return IdentityErrors(result);

    //    user.PasswordResetOtpUsed = true;
    //    user.PasswordResetOtpHash = null;
    //    user.PasswordResetOtpExpiry = null;
    //    user.SecurityStamp = Guid.NewGuid().ToString();
    //    return await UpdateAsync(user);
    //}

    //public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordDTO dto)
    //{
    //    if (dto.NewPassword != dto.ConfirmPassword)
    //        return Result.Fail(Error.Validation("Identity.PasswordMismatch", "كلمتا المرور غير متطابقتين."));

    //    var user = await _userManager.FindByIdAsync(userId);
    //    if (user is null || user.IsDeleted) return Result.Fail(Error.NotFound());

    //    var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
    //    if (!result.Succeeded) return IdentityErrors(result);

    //    user.SecurityStamp = Guid.NewGuid().ToString();
    //    return await UpdateAsync(user);
    //}

    //public async Task<Result> DeleteAccountAsync(string userId, DeleteAccountDTO dto)
    //{
    //    var user = await _userManager.FindByIdAsync(userId);
    //    if (user is null || user.IsDeleted) return Result.Fail(Error.NotFound());

    //    if (!(await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false)).Succeeded)
    //        return Result.Fail(Error.InvalidCredentials());

    //    user.IsDeleted = true;
    //    user.DeletedAt = DateTime.UtcNow;
    //    user.SecurityStamp = Guid.NewGuid().ToString();
    //    return await UpdateAsync(user);
    //}
    #endregion


    //private static bool IsValidOtp(ApplicationUser user, string otp) =>
    //    !user.PasswordResetOtpUsed &&
    //    user.PasswordResetOtpExpiry > DateTime.UtcNow &&
    //    user.PasswordResetOtpAttempts < 5 &&
    //    user.PasswordResetOtpHash == Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));

    //private async Task<Result> UpdateAsync(ApplicationUser user)
    //{
    //    var result = await _userManager.UpdateAsync(user);
    //    return result.Succeeded ? Result.OK() : IdentityErrors(result);
    //}

    //private static Result IdentityErrors(IdentityResult result) =>
    //    Result.Fail(Error.Validation("Identity.Validation", string.Join("; ", result.Errors.Select(x => x.Description))));



}
