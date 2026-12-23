
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UETHackHub.Models;

namespace UETHackHub.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<EmailVerificationCode> EmailVerificationCodes { get; set; }
        public DbSet<Hackathon> Hackathons { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<JudgeAssignment> JudgeAssignments { get; set; }
        // Stores project evaluations submitted by Judges.
        public DbSet<Evaluation> Evaluations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TeamMember>()
                .HasOne(tm => tm.Team)
                .WithMany(t => t.TeamMembers)
                .HasForeignKey(tm => tm.TeamId)
                .OnDelete(DeleteBehavior.NoAction);

            // A Judge can evaluate a particular submission only once.
            modelBuilder.Entity<Evaluation>()
                .HasIndex(e => new { e.SubmissionId, e.JudgeId })
                .IsUnique();

            modelBuilder.Entity<Submission>()
                .HasIndex(s => s.TeamId)
                .IsUnique();


            // Prevent SQL Server multiple cascade path errors.
            // Deleting a submission will not automatically delete its evaluations.
            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.Submission)
                .WithMany()
                .HasForeignKey(e => e.SubmissionId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
