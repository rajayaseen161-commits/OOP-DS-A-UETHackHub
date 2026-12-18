using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using UETHackHub.Models;
using UETHackHub.Services;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using UETHackHub.Data;

namespace UETHackHub.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly EmailService _emailService;
        private readonly OtpService _otpService;
        // Provides access to the application database.
        private readonly ApplicationDbContext _context;


        public HomeController(
             ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            EmailService emailService,
            OtpService otpService)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _otpService = otpService;
        }
        public IActionResult Privacy()
        {
            return View();
        }


        // Displays all published hackathons to visitors.
        public async Task<IActionResult> Hackathons()
        {
            // Retrieve published hackathons, with upcoming events first.
            var hackathons = await _context.Hackathons
                .Where(h => h.IsPublished)
                .OrderBy(h => h.StartDate)
                .ToListAsync();

            // Send the hackathons to the listing page.
            return View(hackathons);
        }

        // Displays completed hackathons and supports searching by title.




        public async Task<IActionResult> Archive(string searchTerm)
        {
            // Retrieve hackathons whose end dates have passed.
            // Show only completed hackathons published by the Admin.
            var hackathons = _context.Hackathons
                .Where(h => h.IsPublished && h.EndDate < DateTime.Now);

            // Filter hackathons when a search term is provided.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                hackathons = hackathons.Where(h =>
                    h.Title.Contains(searchTerm));
            }

            // Display the newest completed hackathons first.
            var results = await hackathons
                .OrderByDescending(h => h.EndDate)
                .ToListAsync();

            // Preserve the search term in the view.
            ViewBag.SearchTerm = searchTerm;

            return View(results);
        }

        // Displays details of a completed hackathon.
        public async Task<IActionResult> ArchiveDetails(int id)
        {
            // Find the requested completed and published hackathon.
            var hackathon = await _context.Hackathons
                .FirstOrDefaultAsync(h =>
                    h.Id == id &&
                    h.IsPublished &&
                    h.EndDate < DateTime.Now);
