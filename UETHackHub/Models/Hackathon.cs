
using System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class Hackathon
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public DateTime RegistrationDeadline { get; set; }

        [Required]
        public DateTime SubmissionDeadline { get; set; }

        [Range(1, 4)]
        public int MaxTeamSize { get; set; } = 4;

        public bool IsPublished { get; set; } = false;
        // Controls whether the hackathon's results are visible to participants.
        public bool ResultsPublished { get; set; } = false;
    }
}
