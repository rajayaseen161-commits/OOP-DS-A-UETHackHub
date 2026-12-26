
using System.ComponentModel.DataAnnotations;
using UETHackHub.Models;

namespace UETHackHub.Models
{
    public class EmailVerificationCode
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string CodeHash { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }

        public bool IsUsed { get; set; } = false;

        public ApplicationUser? User { get; set; }
    }
}
