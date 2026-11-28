using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using School.Domain.Entities.IdentityModule;

namespace School.Persistence.IdentityData.DbContexts
{
    public class SchoolIdentityDbcontext : IdentityDbContext<ApplicationUser>
    {
        public SchoolIdentityDbcontext(DbContextOptions<SchoolIdentityDbcontext> options)
            : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<ApplicationUser>().HasIndex(x => x.NationalID).IsUnique();
            modelBuilder.Entity<ApplicationUser>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<ApplicationUser>().HasIndex(x => x.UserName).IsUnique();
            modelBuilder.Entity<IdentityRole>().ToTable("Roles");
            modelBuilder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        }

    }
}
