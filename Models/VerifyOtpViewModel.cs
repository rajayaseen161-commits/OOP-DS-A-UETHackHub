
using System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class VerifyOtpViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(6, MinimumLength = 6,
            ErrorMessage = "OTP must contain exactly 6 digits.")]
        [RegularExpression(@"^\d{6}$",
            ErrorMessage = "Enter a valid 6-digit OTP.")]
        public string OTP { get; set; } = string.Empty;
    }
}
