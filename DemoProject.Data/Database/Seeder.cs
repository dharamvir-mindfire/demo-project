using DemoProject.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DemoProject.Database
{
    public static class Seeder
    {
        public static void RoleSeeder(ModelBuilder builder)
        {
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = "7de6b658-4034-4dd8-9480-bb985e5c578e",
                Name = "Admin",
                NormalizedName = "ADMIN"
            });
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = "7e51f693-ff34-49fe-a998-d53192b40e51",
                Name = "Customer",
                NormalizedName = "CUSTOMER"
            });
        }
        public static void FirstUserSeeder(ModelBuilder builder)
        {
            string userId = "7de6b658-4034-4dd8-9480-bb985e5j778e";
            string email = "dharamvir1@mindfiresolutions.com";
            var passwordhasher = new PasswordHasher<ApplicationUser>();
            var user = new ApplicationUser
            {
                Id = userId,
                FullName = "Dharamvir",
                Email = email,
                NormalizedUserName = email.ToUpper(),
                UserName = email
            };
            user.PasswordHash = passwordhasher.HashPassword(user, "Admin@123");
            builder.Entity<ApplicationUser>().HasData();
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string> { RoleId = "7e51f693-ff34-49fe-a998-d53192b40e51", UserId = userId });
        }
    }
}
