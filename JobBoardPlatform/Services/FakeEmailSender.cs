using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace JobBoardPlatform.Services
{
    public class FakeEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Simulate sending email (log to console or do nothing)
            Console.WriteLine($"Email To: {email}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Message: {htmlMessage}");
            return Task.CompletedTask;
        }
    }
}
