using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UETHackHub.Data;
using UETHackHub.Models;

namespace UETHackHub.Controllers
{
    [Authorize(Roles = "Participant")]
    public class TeamController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeamController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Hackathons = await _context.Hackathons.ToListAsync();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Team team)
        {
            var hackathon = await _context.Hackathons
                .FindAsync(team.HackathonId);

            if (hackathon == null)
            {
                ModelState.AddModelError("HackathonId",
                    "Please select a valid Hackathon.");
            }
            else if (hackathon.RegistrationDeadline < DateTime.Now)
            {
                ModelState.AddModelError("HackathonId",
                    "Registration for this Hackathon has closed.");
            }

            ModelState.Remove(nameof(Team.LeaderId));
            ModelState.Remove(nameof(Team.InvitationCode));

            if (!ModelState.IsValid)
            {
                ViewBag.Hackathons = await _context.Hackathons.ToListAsync();
                return View(team);
            }
            

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            bool alreadyInHackathon = await _context.TeamMembers
    .Include(tm => tm.Team)
    .AnyAsync(tm =>
        tm.UserId == user.Id &&
        tm.Team!.HackathonId == team.HackathonId);

            if (alreadyInHackathon)
            {
                ModelState.AddModelError("",
                    "You are already part of a team in this Hackathon.");

                ViewBag.Hackathons = await _context.Hackathons.ToListAsync();
                return View(team);
            }

            team.LeaderId = user.Id;
            team.InvitationCode = Guid.NewGuid().ToString("N")[..8].ToUpper();
            team.CreatedAt = DateTime.Now;

            _context.Teams.Add(team);

            await _context.SaveChangesAsync();

            var teamMember = new TeamMember
            {
                TeamId = team.Id,
                UserId = user.Id
            };

            _context.TeamMembers.Add(teamMember);

            await _context.SaveChangesAsync();

            return RedirectToAction("MyTeams");
        }

        public IActionResult Index()
        {
            return RedirectToAction("MyTeams");
        }
        public async Task<IActionResult> MyTeams()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var teams = await _context.TeamMembers
                .Where(tm => tm.UserId == user.Id)
                .Include(tm => tm.Team)
                    .ThenInclude(t => t!.Hackathon)
                .Select(tm => tm.Team)
                .ToListAsync();

            return View(teams);
        }

        [HttpGet]
        public IActionResult Join()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(string invitationCode)
        {
            if (string.IsNullOrWhiteSpace(invitationCode))
            {
                ModelState.AddModelError("", "Please enter an invitation code.");
                return View();
            }

            var team = await _context.Teams
                .Include(t => t.Hackathon)
                .FirstOrDefaultAsync(t =>
                    t.InvitationCode == invitationCode.Trim().ToUpper());

            if (team == null)
            {
                ModelState.AddModelError("", "Invalid invitation code.");
                return View();
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            bool alreadyInHackathon = await _context.TeamMembers
    .Include(tm => tm.Team)
    .AnyAsync(tm =>
        tm.UserId == user.Id &&
        tm.Team!.HackathonId == team.HackathonId);

            if (alreadyInHackathon)
            {
                ModelState.AddModelError("",
                    "You are already part of a team in this Hackathon.");
                return View();
            }

            if (team.Hackathon!.RegistrationDeadline < DateTime.Now)
            {
                ModelState.AddModelError("", "Registration for this Hackathon has closed.");
                return View();
            }

            int memberCount = await _context.TeamMembers
                .CountAsync(tm => tm.TeamId == team.Id);

            if (memberCount >= team.Hackathon.MaxTeamSize)
            {
                ModelState.AddModelError("", "This team has reached its maximum size.");
                return View();
            }

            var teamMember = new TeamMember
            {
                TeamId = team.Id,
                UserId = user.Id
            };

            _context.TeamMembers.Add(teamMember);

            await _context.SaveChangesAsync();

            return RedirectToAction("MyTeams");
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            bool isMember = await _context.TeamMembers
                .AnyAsync(tm => tm.TeamId == id && tm.UserId == user.Id);

            var submission = await _context.Submissions
    .FirstOrDefaultAsync(s => s.TeamId == id);

            ViewBag.Submission = submission;

            if (!isMember)
                return Forbid();

            var team = await _context.Teams
                .Include(t => t.Hackathon)
                .Include(t => t.Leader)
                .Include(t => t.TeamMembers)
                    .ThenInclude(tm => tm.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (team == null)
                return NotFound();

            return View(team);
        }


        // Allows Participants to view results of published hackathons.
        public async Task<IActionResult> Results(int hackathonId)
        {
            // Find the selected hackathon.
            var hackathon = await _context.Hackathons
                .FirstOrDefaultAsync(h => h.Id == hackathonId);

            if (hackathon == null)
                return NotFound();

            // Prevent Participants from viewing unpublished results.
            if (!hackathon.ResultsPublished)
                return NotFound();

            // Retrieve all project submissions for this hackathon.
            var submissions = await _context.Submissions
                .Include(s => s.Team)
                .Where(s => s.Team != null &&
                            s.Team.HackathonId == hackathonId)
                .ToListAsync();

            // Retrieve all Judges' evaluations for these projects.
            var evaluations = await _context.Evaluations
                .Where(e => e.Submission != null &&
                            e.Submission.Team != null &&
                            e.Submission.Team.HackathonId == hackathonId)
                .ToListAsync();

            // Pass the information to the Participant Results view.
            ViewBag.Hackathon = hackathon;
            ViewBag.Evaluations = evaluations;

            return View(submissions);
        }

        // Shows Participants all hackathons whose results have been published.
        public async Task<IActionResult> PublishedResults()
        {
            // Retrieve only hackathons with published results.
            var hackathons = await _context.Hackathons
                .Where(h => h.ResultsPublished)
                .ToListAsync();

            // Send the published hackathons to the view.
            return View(hackathons);
        }

    }
}
