sing System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public int HackathonId { get; set; }

        public Hackathon? Hackathon { get; set; }

        [Required]
        public string LeaderId { get; set; } = string.Empty;

        public ApplicationUser? Leader { get; set; }

        [Required]
        [StringLength(20)]
        public string InvitationCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    }
}
