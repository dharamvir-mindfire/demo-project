using Microsoft.AspNetCore.Identity;

namespace DemoProject.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
