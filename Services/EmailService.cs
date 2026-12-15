
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace EngageTrack.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string message)
        {
            var settings = _configuration.GetSection("EmailSettings");

            using var smtpClient = new SmtpClient(
                settings["Host"],
                int.Parse(settings["Port"]!))
            {
                UseDefaultCredentials = false,

                Credentials = new NetworkCredential(
                    settings["Username"],
                    settings["Password"]),

                EnableSsl = bool.Parse(settings["EnableSsl"]!)
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(settings["FromEmail"]!),
                Subject = subject,
                Body = message,
                IsBodyHtml = false
            };

            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
