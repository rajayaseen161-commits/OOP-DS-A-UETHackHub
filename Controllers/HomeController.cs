using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using OOP_DS_A_UETHackHub.Models;
using System.Diagnostics;
using System.Text;
using UETHackHub.Data;
using UETHackHub.Models;
using UETHackHub.Services;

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

            // Return a 404 error if the hackathon does not exist.
            if (hackathon == null)
            {
                return NotFound();
            }

            // Retrieve all tracks belonging to this hackathon.
            ViewBag.Tracks = await _context.Tracks
                .Where(t => t.HackathonId == id)
                .ToListAsync();

            // Send the hackathon to its details page.
            return View(hackathon);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }



        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingRollNumber = await _userManager.Users
                .AnyAsync(u => u.RollNumber == model.RollNumber);

            if (existingRollNumber)
            {
                ModelState.AddModelError("RollNumber", "This roll number is already registered.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                RollNumber = model.RollNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Participant");


                return RedirectToAction("ChooseVerification", new { email = user.Email });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid email or password.");