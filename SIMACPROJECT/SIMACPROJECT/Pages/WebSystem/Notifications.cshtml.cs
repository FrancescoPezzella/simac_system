using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.EmailServices;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.WebSystem
{
    public class NotificationModel : PageModel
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

        [BindProperty(SupportsGet = false)]
        public List<string> SelectedUsernames { get; set; }

        [BindProperty]
        public string SelectedRole { get; set; }

        [BindProperty]
        public bool SendToAll { get; set; }

        public List<string> AllRoles { get; private set; }

        public List<RoleManagerModel> UsersWithRoles { get; private set; }


        public NotificationModel(DatabaseService db, EmailService es, UserService userService)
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
            AllRoles = await _databaseService.GetAllRoleNamesAsync();
            UsersWithRoles = await _databaseService.GetAllUsernamesWithRolesAsync();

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

            var (sent, failed) = await _emailService.SendBulkEmailAsync(emails, "Test Subject", "Test Message");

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
        private async Task ReloadUsersWithRoles()
        {
            AllRoles = await _databaseService.GetAllRoleNamesAsync();
            UsersWithRoles = await _databaseService.GetAllUsernamesWithRolesAsync();
        }

        public async Task<IActionResult> OnPostSendToSelectionAsync()
        {
            Console.WriteLine("=== OnPostSendToSelectionAsync ===");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("Model state is invalid.");
                await ReloadUsersWithRoles();
                return Page();
            }

            var targetUsernames = new HashSet<string>();

            if (SendToAll)
            {
                var allUsernames = await _databaseService.GetAllUsernamesAsync();
                foreach (var user in allUsernames)
                    targetUsernames.Add(user);
            }
            else if (SelectedUsernames != null && SelectedUsernames.Any())
            {
                foreach (var user in SelectedUsernames)
                    targetUsernames.Add(user);
            }
            else if (!string.IsNullOrWhiteSpace(SelectedRole))
            {
                var roleUsers = await _databaseService.GetUsernamesByRoleAsync(SelectedRole);
                foreach (var user in roleUsers)
                    targetUsernames.Add(user);
            }


            Console.WriteLine("Final selected usernames: " + string.Join(", ", targetUsernames));

            if (!targetUsernames.Any())
            {
                StatusMessage = "Please select at least one user or role.";
                await ReloadUsersWithRoles();
                return Page();
            }

            var targetEmails = await _databaseService.GetEmailsByUsernamesAsync(targetUsernames.ToList());
            var (sent, failed) = await _emailService.SendBulkEmailAsync(targetEmails, Subject, Message);

            StatusMessage = sent > 0 && failed.Count == 0
                ? $"Emails successfully sent to {sent} users."
                : sent > 0
                    ? $"Sent to {sent} users, failed for {failed.Count}."
                    : "No emails were sent.";

            return RedirectToPage();
        }

    }
}