
using System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class Submission
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(3000)]
        public string Abstract { get; set; } = string.Empty;

        [StringLength(500)]
        public string TechnologyStack { get; set; } = string.Empty;

        [Required]
        [Url]
        public string RepoURL { get; set; } = string.Empty;

        [Required]
        [Url]
        public string DemoURL { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public int TeamId { get; set; }

        public Team? Team { get; set; }
    }
}
