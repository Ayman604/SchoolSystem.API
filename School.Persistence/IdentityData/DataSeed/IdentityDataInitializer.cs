using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using School.Domain.Contracts;
using School.Domain.Entities.IdentityModule;

namespace School.Persistence.IdentityData.DataSeed
{
    public class IdentityDataInitializer : IDataInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataInitializer> _logger;

        public IdentityDataInitializer(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<IdentityDataInitializer> logger
            )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }
        public async Task InitializeAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("Teacher"));
                    await _roleManager.CreateAsync(new IdentityRole("Student"));
                    await _roleManager.CreateAsync(new IdentityRole("Parent"));

                }
                if (!_userManager.Users.Any())
                {
                    //  12 07127386


                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while Seeding Database,{ex.Message} happened");
            }
        }
    }
}
