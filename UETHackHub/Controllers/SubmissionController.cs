
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UETHackHub.Data;
using UETHackHub.Models;

namespace UETHackHub.Controllers
{
    [Authorize(Roles = "Participant")]
    public class SubmissionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SubmissionController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int teamId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            bool isMember = await _context.TeamMembers
                .AnyAsync(tm => tm.TeamId == teamId && tm.UserId == user.Id);

            if (!isMember)
                return Forbid();

            var team = await _context.Teams
                .Include(t => t.Hackathon)
                .FirstOrDefaultAsync(t => t.Id == teamId);

            if (team == null)
                return NotFound();

            if (team.Hackathon!.SubmissionDeadline < DateTime.Now)
            {
                TempData["Error"] = "The submission deadline has passed.";
                return RedirectToAction("Details", "Team", new { id = teamId });
            }

            bool alreadySubmitted = await _context.Submissions
                .AnyAsync(s => s.TeamId == teamId);

            if (alreadySubmitted)
            {
                TempData["Error"] = "Your team has already submitted its project.";
                return RedirectToAction("Details", "Team", new { id = teamId });
            }

            ViewBag.TeamId = teamId;
            ViewBag.TeamName = team.Name;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int teamId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            bool isMember = await _context.TeamMembers
                .AnyAsync(tm => tm.TeamId == teamId && tm.UserId == user.Id);

            if (!isMember)
                return Forbid();

            var team = await _context.Teams
                .Include(t => t.Hackathon)
                .FirstOrDefaultAsync(t => t.Id == teamId);

            if (team == null)
                return NotFound();

            if (team.Hackathon!.SubmissionDeadline < DateTime.Now)
            {
                TempData["Error"] = "The submission deadline has passed. Editing is closed.";
                return RedirectToAction("Details", "Team", new { id = teamId });
            }

            var submission = await _context.Submissions
                .FirstOrDefaultAsync(s => s.TeamId == teamId);

            if (submission == null)
                return NotFound();

            return View(submission);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Submission submission)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var team = await _context.Teams
                .Include(t => t.Hackathon)
                .FirstOrDefaultAsync(t => t.Id == submission.TeamId);

            if (team == null)
                return NotFound();

            bool isMember = await _context.TeamMembers
                .AnyAsync(tm => tm.TeamId == team.Id && tm.UserId == user.Id);

            if (!isMember)
                return Forbid();

            if (team.Hackathon!.SubmissionDeadline < DateTime.Now)
            {
                TempData["Error"] = "The submission deadline has passed. Editing is closed.";
                return RedirectToAction("Details", "Team", new { id = team.Id });
            }

            var existingSubmission = await _context.Submissions
                .FirstOrDefaultAsync(s => s.TeamId == team.Id);

            if (existingSubmission == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(submission);

            existingSubmission.Title = submission.Title;
            existingSubmission.Abstract = submission.Abstract;
            existingSubmission.TechnologyStack = submission.TechnologyStack;
            existingSubmission.RepoURL = submission.RepoURL;
            existingSubmission.DemoURL = submission.DemoURL;

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Team", new { id = team.Id });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Submission submission)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var team = await _context.Teams
                .Include(t => t.Hackathon)
                .FirstOrDefaultAsync(t => t.Id == submission.TeamId);

            if (team == null)
                return NotFound();

            bool isMember = await _context.TeamMembers
                .AnyAsync(tm =>
                    tm.TeamId == team.Id &&
                    tm.UserId == user.Id);

            if (!isMember)
                return Forbid();

            if (team.Hackathon!.SubmissionDeadline < DateTime.Now)
            {
                ModelState.AddModelError("", "The submission deadline has passed.");
            }

            bool alreadySubmitted = await _context.Submissions
                .AnyAsync(s => s.TeamId == team.Id);

            if (alreadySubmitted)
            {
                ModelState.AddModelError("", "Your team has already submitted.");
            }

            submission.Id = 0;
            submission.TeamId = team.Id;
            submission.Team = null;
            submission.SubmittedAt = DateTime.Now;

            if (!ModelState.IsValid)
            {
                ViewBag.TeamId = team.Id;
                ViewBag.TeamName = team.Name;
                return View(submission);
            }

            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Team", new { id = team.Id });
        }

    }
}
