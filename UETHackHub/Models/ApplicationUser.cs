
using Microsoft.AspNetCore.Identity;

namespace UETHackHub.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public string RollNumber { get; set; } = string.Empty;
    }
}
