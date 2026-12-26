
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UETHackHub.Data;
using UETHackHub.Models;

namespace UETHackHub.Controllers
{
    // Only users with the Judge role can access this controller.
    [Authorize(Roles = "Judge")]
    public class JudgeController : Controller
    {
        // Database connection and current-user management.
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // Receive the required services through dependency injection.
        public JudgeController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Display hackathons assigned to the logged-in Judge.
        public async Task<IActionResult> Index()
        {
            // Identify the currently logged-in user.
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            // Retrieve this Judge's assignments and related hackathon details.
            var assignments = await _context.JudgeAssignments
                .Include(ja => ja.Hackathon)
                .Where(ja => ja.JudgeId == user.Id)
                .ToListAsync();

            // Send the assignments to the Index view.
            return View(assignments);


        }

        // Displays project submissions for a particular hackathon.

        // Displays project submissions and their evaluation status.
        public async Task<IActionResult> Projects(int hackathonId)
        {
            // Identify the currently logged-in Judge.
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            // Verify that this Judge is assigned to the requested hackathon.
            bool isAssigned = await _context.JudgeAssignments
                .AnyAsync(ja =>
                    ja.HackathonId == hackathonId &&
                    ja.JudgeId == user.Id);

            if (!isAssigned)
                return Forbid();

            // Retrieve all project submissions for this hackathon.
            var submissions = await _context.Submissions
                .Include(s => s.Team)
                .Where(s => s.Team != null &&
                            s.Team.HackathonId == hackathonId)
                .ToListAsync();

            // Retrieve the current Judge's evaluations for these projects.
            var evaluations = await _context.Evaluations
                .Where(e => e.JudgeId == user.Id)
                .ToListAsync();

            // Pass evaluations to the view so it can display their status.
            ViewBag.Evaluations = evaluations;

            return View(submissions);
        }


        // Open the evaluation form for a selected project submission.
        [HttpGet]
        public async Task<IActionResult> Evaluate(int submissionId)
        {
            // Identify the currently logged-in Judge.
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            // Find the requested submission and its team's hackathon.
            var submission = await _context.Submissions
                .Include(s => s.Team)
                .FirstOrDefaultAsync(s => s.Id == submissionId);

            if (submission == null || submission.Team == null)
                return NotFound();

            // Check whether this Judge is assigned to the submission's hackathon.
            bool isAssigned = await _context.JudgeAssignments
                .AnyAsync(ja =>
                    ja.HackathonId == submission.Team.HackathonId &&
                    ja.JudgeId == user.Id);

            // Prevent access to projects from unassigned hackathons.
            if (!isAssigned)
                return Forbid();

            // Check whether this Judge has already evaluated this submission.
            var existingEvaluation = await _context.Evaluations
                .FirstOrDefaultAsync(e =>
                    e.SubmissionId == submissionId &&
                    e.JudgeId == user.Id);

            // If an evaluation exists, open it for editing.
            if (existingEvaluation != null)
                return View(existingEvaluation);

            // Otherwise, create a new evaluation form.
            return View(new Evaluation
            {
                SubmissionId = submissionId
            });
        }


        // Save a new evaluation or update an existing one.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Evaluate(Evaluation evaluation)
        {
            // Identify the currently logged-in Judge.
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            // Find the submission being evaluated.
            var submission = await _context.Submissions
                .Include(s => s.Team)
                .FirstOrDefaultAsync(s => s.Id == evaluation.SubmissionId);

            if (submission == null || submission.Team == null)
                return NotFound();

            // Confirm that this Judge is assigned to the hackathon.
            bool isAssigned = await _context.JudgeAssignments
                .AnyAsync(ja =>
                    ja.HackathonId == submission.Team.HackathonId &&
                    ja.JudgeId == user.Id);

            if (!isAssigned)
                return Forbid();

            // Set the Judge ID using the currently logged-in Judge.
            evaluation.JudgeId = user.Id;

            // The form does not send JudgeId, so remove its automatic
            // required-field validation error.
            ModelState.Remove(nameof(evaluation.JudgeId));

            // Validate the remaining fields.
            if (!ModelState.IsValid)
                return View(evaluation);

            // Find an existing evaluation by this Judge for this submission.
            var existingEvaluation = await _context.Evaluations
                .FirstOrDefaultAsync(e =>
                    e.SubmissionId == evaluation.SubmissionId &&
                    e.JudgeId == user.Id);

            if (existingEvaluation == null)
            {
                // Create a new evaluation and associate it with the logged-in Judge.
                evaluation.JudgeId = user.Id;
                evaluation.EvaluatedAt = DateTime.Now;

                _context.Evaluations.Add(evaluation);
            }
            else
            {
                // Update the existing evaluation instead of creating a duplicate.
                existingEvaluation.Innovation = evaluation.Innovation;
                existingEvaluation.TechnicalExecution = evaluation.TechnicalExecution;
                existingEvaluation.Presentation = evaluation.Presentation;
                existingEvaluation.Feedback = evaluation.Feedback;
                existingEvaluation.EvaluatedAt = DateTime.Now;
            }

            // Save the evaluation in the database.
            await _context.SaveChangesAsync();

            TempData["Success"] = "Evaluation saved successfully.";

            // Return to the project's list.
            return RedirectToAction("Projects", new
            {
                hackathonId = submission.Team.HackathonId
            });
        }

    }
}
