
using System.Net;
using System.Net.Mail;

namespace Project_tracker.BusinessLogic.Email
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
            string body)
        {
            var emailSettings = _configuration
                .GetSection("EmailSettings");

            string email = emailSettings["Email"]!;
            string appPassword = emailSettings["AppPassword"]!;
            string smtpServer = emailSettings["SmtpServer"]!;
            int port = emailSettings.GetValue<int>("Port");

            using var message = new MailMessage();

            message.From = new MailAddress(email);
            message.To.Add(toEmail);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var smtpClient = new SmtpClient(smtpServer, port);

            smtpClient.Credentials = new NetworkCredential(
                email,
                appPassword
            );

            smtpClient.EnableSsl = true;

            await smtpClient.SendMailAsync(message);
        }
    }
}
