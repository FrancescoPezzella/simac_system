using MailKit.Net.Smtp;
using MailKit.Net.Imap;
using MimeKit;
using MailKit.Search;
using MailKit;

namespace SIMACPROJECT.EmailSystem
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Your App", _configuration["SmtpSettings:FromEmail"]));
            message.To.Add(new MailboxAddress("Recipient", toEmail));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(
                _configuration["SmtpSettings:Server"],
                int.Parse(_configuration["SmtpSettings:Port"]),
                bool.Parse(_configuration["SmtpSettings:EnableSsl"]));

            await client.AuthenticateAsync(
                _configuration["SmtpSettings:Username"],
                _configuration["SmtpSettings:Password"]);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public List<MimeMessage> FetchInboxEmails(int maxCount = 10)
        {
            using var client = new ImapClient();
            client.Connect(
                _configuration["ImapSettings:Server"],
                int.Parse(_configuration["ImapSettings:Port"]),
                bool.Parse(_configuration["ImapSettings:UseSsl"]));

            client.Authenticate(
                _configuration["ImapSettings:Username"],
                _configuration["ImapSettings:Password"]);

            client.Inbox.Open(FolderAccess.ReadOnly);
            var messages = new List<MimeMessage>();

            foreach (var uid in client.Inbox.Search(SearchQuery.All).Take(maxCount))
            {
                var message = client.Inbox.GetMessage(uid);
                messages.Add(message);
            }

            client.Disconnect(true);
            return messages;
        }
    }
}
