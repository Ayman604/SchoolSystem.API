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
                    //Create Object from Application User.
                    var UserAyman = new ApplicationUser
                    {
                        NationalID = "1604604604",
                        DisplayName = "Ayman Elzoghby",
                        UserName = "AymanElzoghby",
                        Email = "aymanelzoghby090@gmail.com",
                        PhoneNumber = "0558009730",
                    };


                    // Create User and password.
                    await _userManager.CreateAsync(UserAyman, "Aym@n_ElZ0ghby6o4");

                    //Give User his roles.
                    var RolesAyman = new List<string> { "SuperAdmin", "Admin", "Teacher" };
                    // Assign Roles for their owned User.
                    await _userManager.AddToRolesAsync(UserAyman, RolesAyman);


                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while Seeding Database,{ex.Message} happened");
            }
        }
    }
}
