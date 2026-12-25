using System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class TeamMember
    {
        public int Id { get; set; }

        public int TeamId { get; set; }

        public Team? Team { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.Now;
    }
}
