using System.ComponentModel.DataAnnotations;
using BusinessLogicLayer.Services.EmailServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.IO;
using BusinessLogicLayer.Services;

namespace SIMACPROJECT.Pages.System
{
    public class SendNotificationModel : PageModel
    {
        private readonly DatabaseService _databaseService;
        private readonly EmailService _emailService;
        private readonly UserService _userService;

        public string role { get; private set; }
        public int UserCount { get; private set; }

        [TempData]
        public string StatusMessage { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Subject is required")]
        public string Subject { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Message content is required")]
        public string Message { get; set; }
        public List<string> Usernames { get; private set; }

        public SendNotificationModel(DatabaseService db, EmailService es, UserService userService)
        {
            _databaseService = db;
            _emailService = es;
            _userService = userService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var emails = await _databaseService.GetAllUserEmailsAsync();
            UserCount = emails.Count;
            Usernames = await _databaseService.GetAllUsernamesAsync();

            var username = User.Identity?.Name;

            role = await _userService.GetRoleFromUsernameAsync(username);
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToPage("/Index");
            }

            if (role == "Administrator" || role == "Developer" || role == "SimacAdministrator")
            {
                return Page();
            }

            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var emails = await _databaseService.GetAllUserEmailsAsync();
            UserCount = emails.Count;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (UserCount == 0)
            {
                StatusMessage = "No users found to notify.";
                return RedirectToPage();
            }

            // Send emails in bulk
            var (sent, failed) = await _emailService.SendBulkEmailAsync(emails, Subject, Message);

            if (sent > 0 && failed.Count == 0)
            {
                StatusMessage = $"Success! Notification sent to all {sent} users.";
            }
            else if (sent > 0 && failed.Count > 0)
            {
                StatusMessage = $"Partial success: Sent to {sent} users. Failed to send to {failed.Count} users.";
            }
            else
            {
                StatusMessage = "Failed to send notifications. Check your email settings.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostTestEmailAsync() //test email
        {
            string testEmail = "kseniia15@gmail.com";

            bool result = await _emailService.SendEmailAsync(
                testEmail,
                "Test Notification from SIMAC Project",
                "This is a test email to verify that the notification system is working correctly.");

            if (result)
            {
                StatusMessage = $"Test email sent successfully to {testEmail}";
            }
            else
            {
                StatusMessage = $"Failed to send test email to {testEmail}. Check your email settings.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSendEmailToSpecificUsers()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();
            var selectedUsernames = JsonSerializer.Deserialize<List<string>>(body);

            if (selectedUsernames == null || !selectedUsernames.Any())
            {
                return new JsonResult(new { success = false, message = "No users selected." });
            }

            var emails = await _databaseService.GetEmailsByUsernamesAsync(selectedUsernames);

            var (sent, failed) = await _emailService.SendBulkEmailAsync(emails,"Test Subject" , "Test Message");

            string resultMessage;
            if (sent > 0 && failed.Count == 0)
            {
                resultMessage = $"Emails successfully sent to {sent} users.";
            }
            else if (sent > 0)
            {
                resultMessage = $"Sent to {sent} users, failed for {failed.Count}.";
            }
            else
            {
                resultMessage = "No emails were sent.";
            }

            return new JsonResult(new { success = true, message = resultMessage });
        }
    }
}