using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.EmailServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BusinessLogicLayer.Services.EmailServices;
using DataAccessLayer.Domain;

namespace SIMACPROJECT.Pages.System
{
    public class NotificationModel : PageModel
    {
        private readonly DatabaseService _databaseService;
        private readonly EmailService _emailService;

        public int UserCount { get; private set; }

        [TempData]
        public string StatusMessage { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Subject is required")]
        public string Subject { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; }

        [BindProperty]
        public string SelectedRole { get; set; }

        [BindProperty(SupportsGet = false)]
        public List<string> SelectedUsernames { get; set; }

        public List<string> AllRoles { get; private set; }

        public List<RoleManagerModel> UsersWithRoles { get; private set; } 

        public SendNotificationModel(DatabaseService databaseService, EmailService emailService)
        {
            _databaseService = databaseService;
            _emailService = emailService;
        }

        public async Task OnGetAsync()
        {
            var emails = await _databaseService.GetAllUserEmailsAsync();
            UserCount = emails.Count;

            var allUsers = await _databaseService.GetAllUsernamesWithRolesAsync();

            AllRoles = await _databaseService.GetAllRoleNamesAsync();

            var roleOrder = AllRoles.Select((role, index) => new { role, index })
                                    .ToDictionary(x => x.role, x => x.index + 1);

            UsersWithRoles = allUsers
                .OrderBy(u => roleOrder.ContainsKey(u.Role.Name) ? roleOrder[u.Role.Name] : 99)
                .ThenBy(u => u.Account.Username)
                .ToList();
        }


        public async Task<IActionResult> OnPostSendToSelectionAsync()
        {
            if (!ModelState.IsValid)
            {
                await ReloadUsersWithRoles();
                return Page();
            }

            var targetUsernames = new HashSet<string>();

            //  Add users from selected role (if any)
            if (!string.IsNullOrWhiteSpace(SelectedRole))
            {
                var allUsers = await _databaseService.GetAllUsernamesWithRolesAsync();
                var roleUsers = allUsers
                    .Where(u => u.Role.Name == SelectedRole)
                    .Select(u => u.Account.Username);


                foreach (var user in roleUsers)
                    targetUsernames.Add(user);
            }

            // Manually read selected usernames from form if Razor binding failed
            if (Request.HasFormContentType)
            {
                var formValues = Request.Form["SelectedUsernames"];
                SelectedUsernames = formValues.ToList(); // ? manually populate the bound list
            }

            if (SelectedUsernames != null && SelectedUsernames.Any())
            {
                foreach (var user in SelectedUsernames)
                    targetUsernames.Add(user);
            }


            // Neither role nor users selected
            if (!targetUsernames.Any())
            {
                StatusMessage = "Please select a role and/or specific users to send the message to.";
                await ReloadUsersWithRoles();
                return Page();
            }

            // Retrieve email addresses for selected usernames
            var targetEmails = await _databaseService.GetEmailsByUsernamesAsync(targetUsernames.ToList());

            if (!targetEmails.Any())
            {
                StatusMessage = "No email addresses found for the selected users.";
                await ReloadUsersWithRoles();
                return Page();
            }

            // Send email
            var (sent, failed) = await _emailService.SendBulkEmailAsync(targetEmails, Subject, Message);

            StatusMessage = sent > 0 && failed.Count == 0
                ? $"Emails successfully sent to {sent} users."
                : sent > 0
                    ? $"Sent to {sent} users, failed for {failed.Count}."
                    : "No emails were sent.";

            return RedirectToPage();
        }
        private async Task ReloadUsersWithRoles()
        {
            var allUsers = await _databaseService.GetAllUsernamesWithRolesAsync();

            AllRoles = await _databaseService.GetAllRoleNamesAsync();

            var roleOrder = AllRoles.Select((role, index) => new { role, index })
                                    .ToDictionary(x => x.role, x => x.index + 1);

            UsersWithRoles = allUsers
                .OrderBy(u => roleOrder.ContainsKey(u.Role.Name) ? roleOrder[u.Role.Name] : 99)
                .ThenBy(u => u.Account.Username)
                .ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var emails = await _databaseService.GetAllUserEmailsAsync();
            UserCount = emails.Count;

            if (emails.Count == 0)
            {
                StatusMessage = "No users found to notify.";
                return RedirectToPage();
            }

            var (sent, failed) = await _emailService.SendBulkEmailAsync(emails, Subject, Message);

            StatusMessage = sent > 0 && failed.Count == 0
                ? $"Success! Sent to {sent} users."
                : sent > 0
                    ? $"Partial success. Sent to {sent}, failed for {failed.Count}."
                    : "Failed to send notifications.";

            return RedirectToPage();
        }
    }
}