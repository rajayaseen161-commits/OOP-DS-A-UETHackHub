
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace UETHackHub.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string recipient,
            string subject,
            string message)
        {
            var email = new MimeMessage();

            string sender = _configuration["EmailSettings:Email"]!;
            string password = _configuration["EmailSettings:AppPassword"]!;

            email.From.Add(new MailboxAddress("UETHackHub", sender));
            email.To.Add(MailboxAddress.Parse(recipient));
            email.Subject = subject;

            email.Body = new TextPart("plain")
            {
                Text = message
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(sender, password);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }
    }
}
