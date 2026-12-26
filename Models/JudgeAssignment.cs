
using System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class JudgeAssignment
    {
        public int Id { get; set; }

        public int HackathonId { get; set; }

        public Hackathon? Hackathon { get; set; }

        [Required]
        public string JudgeId { get; set; } = string.Empty;

        public ApplicationUser? Judge { get; set; }
    }
}
