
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

