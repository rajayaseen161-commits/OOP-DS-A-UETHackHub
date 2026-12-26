
using System.ComponentModel.DataAnnotations;

namespace UETHackHub.Models
{
    public class Evaluation
    {
        public int Id { get; set; }

        // The project submission being evaluated.
        public int SubmissionId { get; set; }

        public Submission? Submission { get; set; }

        // The Judge who evaluated this project.
        [Required]
        public string JudgeId { get; set; } = string.Empty;

        public ApplicationUser? Judge { get; set; }

        // Scores for the three evaluation criteria (1 to 10).
        [Range(1, 10)]
        public int Innovation { get; set; }

        [Range(1, 10)]
        public int TechnicalExecution { get; set; }

        [Range(1, 10)]
        public int Presentation { get; set; }

        // Written comments provided by the Judge.
        [Required]
        [StringLength(2000)]
        public string Feedback { get; set; } = string.Empty;

        // Records when the evaluation was submitted.
        public DateTime EvaluatedAt { get; set; } = DateTime.Now;
    }
}
