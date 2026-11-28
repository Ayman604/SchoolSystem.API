using Microsoft.AspNetCore.Identity;

namespace School.Domain.Entities.IdentityModule
{
    public class ApplicationUser : IdentityUser
    {
        public string NationalID { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
    }
}
