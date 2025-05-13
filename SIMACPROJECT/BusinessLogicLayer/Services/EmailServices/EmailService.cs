using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace BusinessLogicLayer.Services.EmailServices
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();

                message.From.Add(new MailboxAddress("CAMIS Security & Awareness", _configuration["SmtpSettings:FromEmail"])); // your Gmail
                message.To.Add(new MailboxAddress("Receiver Name", toEmail));  // test recipient
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using var client = new SmtpClient();
                int port = int.Parse(_configuration["SmtpSettings:Port"]);
                await client.ConnectAsync(_configuration["SmtpSettings:Server"], port, SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(
                    _configuration["SmtpSettings:Username"],
                    _configuration["SmtpSettings:Password"]);

                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public async Task<(int successful, List<string> failed)> SendBulkEmailAsync(List<string> toEmails, string subject, string body)
        {
            int successful = 0;
            var failed = new List<string>();

            foreach (var email in toEmails)
            {
                bool result = await SendEmailAsync(email, subject, body);
                if (result)
                {
                    successful++;
                }
                else
                {
                    failed.Add(email);
                }

                // Small delay to avoid overwhelming the server
                await Task.Delay(100);
            }

            return (successful, failed);
        }
        
        public async Task<(int successful, List<string> failed)> SendEmailToSpecificListAsync(List<string> toEmails, string subject, string body)
        {
            int successful = 0;
            var failed = new List<string>();

            foreach (var email in toEmails)
            {
                bool result = await SendEmailAsync(email, subject, body);
                if (result)
                {
                    successful++;
                }
                else
                {
                    failed.Add(email);
                }

                // Small delay to avoid overwhelming the server
                await Task.Delay(100);
            }

            return (successful, failed);
        }
    }
}