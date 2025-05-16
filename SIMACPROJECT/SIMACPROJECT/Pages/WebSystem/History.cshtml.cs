using BusinessLogicLayer.Services;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.WebSystem
{
    public class HistoryModel : PageModel
    {
        private readonly HistoryService _historyService;
        private readonly LogService _logService;
        private readonly UserService _userService;

        public List<LogModel> Logs { get; set; } = new();
        public string FilterTime { get; set; }
        public string FilterActivity { get; set; }

        public HistoryModel(
            HistoryService historyService, LogService logService, UserService userService)
        {
            _historyService = historyService;
            _logService = logService;
            _userService = userService;
        }

        public async Task<IActionResult> OnGetAsync(string time, string activity)
        {
            var username = User.Identity?.Name;
            var role = await _userService.GetRoleFromUsernameAsync(username);

            if (string.IsNullOrEmpty(role))
            {
                return RedirectToPage("/Index");
            }

            FilterTime = time;
            FilterActivity = activity;

            Logs = await _historyService.GetFilteredLogsAsync(time, activity);

            return Page();
        }
    }
}
