
using System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [RegularExpression(
     @"(?i)^\d{4}[sf][a-z]+\d+@student\.uet\.edu\.pk$",
     ErrorMessage = "Enter a valid UET student email, e.g. 2026sds10@student.uet.edu.pk."
 )]
        public string Email { get; set; }

        [Required]
        public string RollNumber { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
