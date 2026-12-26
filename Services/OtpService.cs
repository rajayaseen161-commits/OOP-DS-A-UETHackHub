
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UETHackHub.Data;
using UETHackHub.Models;
using System.Security.Cryptography;

namespace UETHackHub.Services
{
    public class OtpService
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
        private readonly UserManager<ApplicationUser> _userManager;

        public OtpService(
            ApplicationDbContext context,
            EmailService emailService,
            IPasswordHasher<ApplicationUser> passwordHasher,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _emailService = emailService;
            _passwordHasher = passwordHasher;
            _userManager = userManager;
        }

        public async Task SendOtpAsync(ApplicationUser user)
        {
            // Invalidate previous unused codes
            var oldCodes = await _context.EmailVerificationCodes
                .Where(c => c.UserId == user.Id && !c.IsUsed)
                .ToListAsync();

            foreach (var oldCode in oldCodes)
            {
                oldCode.IsUsed = true;
            }

            // Generate a random six-digit OTP
            string otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

            // Hash the OTP before saving it
            string hash = _passwordHasher.HashPassword(user, otp);

            var verificationCode = new EmailVerificationCode
            {
                UserId = user.Id,
                CodeHash = hash,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(5)
            };

            _context.EmailVerificationCodes.Add(verificationCode);

            await _context.SaveChangesAsync();

            // Send the actual OTP to the student's email
            await _emailService.SendEmailAsync(
                user.Email!,
                "UETHackHub - Email Verification",
                $"Your verification code is: {otp}\n\n" +
                "This code expires in 5 minutes."
            );
        }

        
        public async Task<bool> VerifyOtpAsync(ApplicationUser user, string otp)
        {
            var verificationCode = await _context.EmailVerificationCodes
                .Where(c => c.UserId == user.Id && !c.IsUsed)
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync();

            if (verificationCode == null)
            {
                return false;
            }

            if (verificationCode.ExpiresAtUtc < DateTime.UtcNow)
            {
                verificationCode.IsUsed = true;
                await _context.SaveChangesAsync();
                return false;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                verificationCode.CodeHash,
                otp
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return false;
            }


            verificationCode.IsUsed = true;

            user.EmailConfirmed = true;

            var updateResult = await _userManager.UpdateAsync(user);


            if (!updateResult.Succeeded)
            {
                return false;
            }

            await _context.SaveChangesAsync();

            return true;
        }

    }
}
