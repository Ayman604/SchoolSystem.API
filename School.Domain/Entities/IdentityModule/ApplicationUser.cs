using Microsoft.AspNetCore.Identity;

namespace School.Domain.Entities.IdentityModule
{
    public class ApplicationUser : IdentityUser
    {
        public string NationalID { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? PasswordResetOtpHash { get; set; }
        public DateTime? PasswordResetOtpExpiry { get; set; }
        public int PasswordResetOtpAttempts { get; set; }
        public bool PasswordResetOtpUsed { get; set; }
    }
}
