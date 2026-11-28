using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using School.Domain.Entities.IdentityModule;

namespace School.Persistence.IdentityData.DbContexts
{
    public class SchoolIdentityDbcontext : DbContext
    {
        public SchoolIdentityDbcontext(DbContextOptions<SchoolIdentityDbcontext> options)
            : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<IdentityRole>().ToTable("Roles");
            modelBuilder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        }

    }
}
