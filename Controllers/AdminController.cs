using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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