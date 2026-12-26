using MailKit.Security;
using MimeKit;
using MailKit;
using Student.Services.Interface;
namespace Student.Services
{
    public class SmptEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        public SmptEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();

            string sender = _configuration["EmailSettings:Email"]
                ?? throw new InvalidOperationException("EmailSettings:Email is not configured.");

            string password = _configuration["EmailSettings:Password"]
                ?? throw new InvalidOperationException("EmailSettings:Password is not configured.");

            email.From.Add(MailboxAddress.Parse(sender));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;
            email.Body = new TextPart("plain") { Text = body };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            string host = _configuration["EmailSettings:Host"]
                ?? throw new InvalidOperationException("EmailSettings:Host is not configured.");

            int port = int.TryParse(_configuration["EmailSettings:Port"], out int parsedPort) ? parsedPort : 587;

            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(sender, password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }

      
    }


}
