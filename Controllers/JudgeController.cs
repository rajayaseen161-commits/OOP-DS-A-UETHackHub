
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
