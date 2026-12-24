
using DemoProject.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DemoProject.Database
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Ignore<IdentityUserClaim<string>>();
            builder.Ignore<IdentityUserLogin<string>>();
            builder.Ignore<IdentityUserToken<string>>();
            builder.Ignore<IdentityRoleClaim<string>>();
            builder.Entity<Todo>().Property(p => p.Name).HasMaxLength(450);
            Seeder.RoleSeeder(builder);
            Seeder.FirstUserSeeder(builder);
        }
        public virtual DbSet<Todo> Todos { get; set; }
        public virtual DbSet<TodoType> TodoTypes { get; set; }
        public virtual DbSet<AutoDeleteUser> DeleteUsers { get; set; }
    }
}
