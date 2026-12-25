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
