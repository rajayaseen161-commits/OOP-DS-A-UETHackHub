using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using UETHackHub.Data;
using UETHackHub.Models;

namespace UETHackHub.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public AdminController(
     ApplicationDbContext context,
     UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var hackathons = await _context.Hackathons.ToListAsync();

            return View(hackathons);
        }



        [HttpGet]
        public IActionResult CreateHackathon()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHackathon(Hackathon hackathon)
        {
            if (hackathon.EndDate <= hackathon.StartDate)
            {
                ModelState.AddModelError("EndDate",
                    "End date must be after start date.");
            }

            if (hackathon.RegistrationDeadline > hackathon.StartDate)
            {
                ModelState.AddModelError("RegistrationDeadline",
                    "Registration deadline cannot be after the event starts.");
            }

            if (hackathon.SubmissionDeadline > hackathon.EndDate)
            {
                ModelState.AddModelError("SubmissionDeadline",
                    "Submission deadline cannot be after the event ends.");
            }

            if (!ModelState.IsValid)
                return View(hackathon);

            _context.Hackathons.Add(hackathon);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }




        [HttpGet]
        public async Task<IActionResult> EditHackathon(int id)
        {
            var hackathon = await _context.Hackathons.FindAsync(id);

            if (hackathon == null)
                return NotFound();

            return View(hackathon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditHackathon(Hackathon hackathon)
        {
            if (hackathon.EndDate <= hackathon.StartDate)
            {
                ModelState.AddModelError("EndDate",
                    "End date must be after start date.");
            }

            if (hackathon.RegistrationDeadline > hackathon.StartDate)
            {
                ModelState.AddModelError("RegistrationDeadline",
                    "Registration deadline cannot be after the event starts.");
            }

            if (hackathon.SubmissionDeadline > hackathon.EndDate)
            {
                ModelState.AddModelError("SubmissionDeadline",
                    "Submission deadline cannot be after the event ends.");
            }

            if (!ModelState.IsValid)
                return View(hackathon);

            var existingHackathon = await _context.Hackathons.FindAsync(hackathon.Id);

            if (existingHackathon == null)
                return NotFound();

            existingHackathon.Title = hackathon.Title;
            existingHackathon.Description = hackathon.Description;
            existingHackathon.StartDate = hackathon.StartDate;
            existingHackathon.EndDate = hackathon.EndDate;
            existingHackathon.RegistrationDeadline = hackathon.RegistrationDeadline;
            existingHackathon.SubmissionDeadline = hackathon.SubmissionDeadline;
            existingHackathon.MaxTeamSize = hackathon.MaxTeamSize;
            // Save the Admin's publication choice.
            existingHackathon.IsPublished = hackathon.IsPublished;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> DeleteHackathon(int id)
        {
            var hackathon = await _context.Hackathons.FindAsync(id);

            if (hackathon == null)
                return NotFound();

            return View(hackathon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHackathonConfirmed(int id)
        {
            var hackathon = await _context.Hackathons.FindAsync(id);

            if (hackathon == null)
                return NotFound();

            _context.Hackathons.Remove(hackathon);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> CreateTrack()
        {
            ViewBag.Hackathons = await _context.Hackathons.ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTrack(Track track)
        {
            bool hackathonExists = await _context.Hackathons
                .AnyAsync(h => h.Id == track.HackathonId);

            if (!hackathonExists)
            {
                ModelState.AddModelError("HackathonId", "Please select a valid Hackathon.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Hackathons = await _context.Hackathons.ToListAsync();
                return View(track);
            }

            _context.Tracks.Add(track);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Tracks()
        {
            var tracks = await _context.Tracks
                .Include(t => t.Hackathon)
                .ToListAsync();

            return View(tracks);
        }


        [HttpGet]
        public async Task<IActionResult> EditTrack(int id)
        {
            var track = await _context.Tracks.FindAsync(id);

            if (track == null)
                return NotFound();

            ViewBag.Hackathons = await _context.Hackathons.ToListAsync();

            return View(track);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTrack(Track track)
        {
            bool hackathonExists = await _context.Hackathons
                .AnyAsync(h => h.Id == track.HackathonId);

            if (!hackathonExists)
            {
                ModelState.AddModelError("HackathonId", "Please select a valid Hackathon.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Hackathons = await _context.Hackathons.ToListAsync();
                return View(track);
            }

            var existingTrack = await _context.Tracks.FindAsync(track.Id);

            if (existingTrack == null)
                return NotFound();

            existingTrack.Name = track.Name;
            existingTrack.Description = track.Description;
            existingTrack.HackathonId = track.HackathonId;

            await _context.SaveChangesAsync();

            return RedirectToAction("Tracks");
        }
        [HttpGet]
        public async Task<IActionResult> DeleteTrack(int id)
        {
            var track = await _context.Tracks
                .Include(t => t.Hackathon)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (track == null)
                return NotFound();

            return View(track);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTrackConfirmed(int id)
        {
            var track = await _context.Tracks.FindAsync(id);

            if (track == null)
                return NotFound();

            _context.Tracks.Remove(track);

            await _context.SaveChangesAsync();

            return RedirectToAction("Tracks");
        }

        [HttpGet]
        public async Task<IActionResult> AssignJudge()
        {
            ViewBag.Hackathons = await _context.Hackathons.ToListAsync();

            ViewBag.Judges = await _userManager.GetUsersInRoleAsync("Judge");

            return View();
        }

        /*This prevents:
- Assigning nonexistent hackathons.
- Assigning users who aren't judges.
- Assigning the same judge twice to one hackathon.*/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignJudge(int hackathonId, string judgeId)
        {
            bool hackathonExists = await _context.Hackathons
                .AnyAsync(h => h.Id == hackathonId);

            if (!hackathonExists)
                return NotFound();

            var judge = await _userManager.FindByIdAsync(judgeId);

            if (judge == null || !await _userManager.IsInRoleAsync(judge, "Judge"))
            {
                ModelState.AddModelError("", "Please select a valid judge.");
            }

            bool alreadyAssigned = await _context.JudgeAssignments
                .AnyAsync(ja => ja.HackathonId == hackathonId && ja.JudgeId == judgeId);

            if (alreadyAssigned)
            {
                ModelState.AddModelError("", "This judge is already assigned to this hackathon.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Hackathons = await _context.Hackathons.ToListAsync();
                ViewBag.Judges = await _userManager.GetUsersInRoleAsync("Judge");
                return View();
            }

            var assignment = new JudgeAssignment
            {
                HackathonId = hackathonId,
                JudgeId = judgeId
            };

            _context.JudgeAssignments.Add(assignment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Judge assigned successfully.";

            return RedirectToAction("Index");
        }

        // Displays registered users who can be assigned the Judge role.
        [HttpGet]
        public async Task<IActionResult> ManageJudges()
        {
            // Retrieve all registered users from the database.
            var users = await _userManager.Users.ToListAsync();

            // Store eligible users in a separate list.
            var eligibleUsers = new List<ApplicationUser>();

            foreach (var user in users)
            {
                // Exclude users who are already Judges or Admins.
                bool isJudge = await _userManager.IsInRoleAsync(user, "Judge");
                bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

                if (!isJudge && !isAdmin)
                {
                    eligibleUsers.Add(user);
                }
            }

            // Send the eligible users to the ManageJudges view.
            return View(eligibleUsers);
        }

        // Changes an existing Participant's role to Judge.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PromoteToJudge(string userId)
        {
            // Find the selected user using their ID.
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            // Prevent Admin accounts from being promoted.
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                TempData["Error"] = "Admin accounts cannot be promoted to Judge.";
                return RedirectToAction("ManageJudges");
            }

            // Add the Judge role to the selected user.
            var result = await _userManager.AddToRoleAsync(user, "Judge");

            if (result.Succeeded)
            {
                TempData["Success"] = user.FullName + " is now a Judge.";
            }
            else
            {
                TempData["Error"] = "Could not promote this user to Judge.";
            }

            // Return to the user management page.
            return RedirectToAction("ManageJudges");
        }

        // Displays project submissions and their evaluations for a hackathon.
        public async Task<IActionResult> Results(int hackathonId)
        {
            // Find the selected hackathon.
            var hackathon = await _context.Hackathons

             .FirstOrDefaultAsync(h => h.Id == hackathonId);

            if (hackathon == null)
                return NotFound();

            // Retrieve all submissions belonging to this hackathon.
            var submissions = await _context.Submissions
                .Include(s => s.Team)
                .Where(s => s.Team != null &&
                            s.Team.HackathonId == hackathonId)
                .ToListAsync();

            // Retrieve evaluations submitted by all Judges for these projects.
            var evaluations = await _context.Evaluations
                .Include(e => e.Judge)
                .Where(e => e.Submission != null &&
                            e.Submission.Team != null &&
                            e.Submission.Team.HackathonId == hackathonId)
                .ToListAsync();

            // Send the hackathon and evaluation data to the Results view.
            ViewBag.Hackathon = hackathon;
            ViewBag.Evaluations = evaluations;

            return View(submissions);
        }


        // Allows Admin to publish or unpublish hackathon results.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleResultsPublication(int hackathonId)
        {
            // Find the selected hackathon.
            var hackathon = await _context.Hackathons
                .FirstOrDefaultAsync(h => h.Id == hackathonId);

            if (hackathon == null)
                return NotFound();

            // Switch the results publication status.
            hackathon.ResultsPublished = !hackathon.ResultsPublished;

            // Save the updated status in the database.
            await _context.SaveChangesAsync();

            TempData["Success"] = hackathon.ResultsPublished
                ? "Hackathon results published successfully."
                : "Hackathon results unpublished successfully.";

            // Return to the Results page.
            return RedirectToAction("Results", new { hackathonId });
        }

        // Displays platform statistics and KPIs for the Admin.
        public async Task<IActionResult> Dashboard()
        {
            // Count all hackathons.
            ViewBag.TotalHackathons = await _context.Hackathons.CountAsync();

            // Count all registered Participants.
            var participants = await _userManager.GetUsersInRoleAsync("Participant");
            ViewBag.TotalParticipants = participants.Count;

            // Count all registered Judges.
            var judges = await _userManager.GetUsersInRoleAsync("Judge");
            ViewBag.TotalJudges = judges.Count;

            // Count all teams and project submissions.
            ViewBag.TotalTeams = await _context.Teams.CountAsync();
            ViewBag.TotalSubmissions = await _context.Submissions.CountAsync();

            // Count submissions that have received at least one evaluation.
            int evaluatedProjects = await _context.Evaluations
                .Select(e => e.SubmissionId)
                .Distinct()
                .CountAsync();

            ViewBag.EvaluatedProjects = evaluatedProjects;

            // Calculate projects that are still awaiting evaluation.
            ViewBag.PendingEvaluations =
                ViewBag.TotalSubmissions - evaluatedProjects;

            return View();
        }

    }
}
