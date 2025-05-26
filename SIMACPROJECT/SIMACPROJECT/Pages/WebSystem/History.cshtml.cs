using BusinessLogicLayer.Services;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.WebSystem
{
    public class HistoryModel : PageModel
    {
        private readonly HistoryService _historyService;
        private readonly LogService _logService;
        private readonly UserService _userService;
        
        private readonly IStringLocalizer<HistoryModel> _localizer;

        public List<LogModel> Logs { get; set; } = new();
        public string FilterTime { get; set; }
        public string FilterActivity { get; set; }
        
        public string PageTitle;
        public string Header;
        public string FilterByTime;
        public string FilterByActivity;
        public string FilterButton;
        public string Activity;
        public string UserText;
        public string Time;

        public HistoryModel(
            HistoryService historyService, LogService logService, UserService userService, IStringLocalizer<HistoryModel> localizer)
        {
            _historyService = historyService;
            _logService = logService;
            _userService = userService;
            _localizer = localizer;
        }

        public async Task<IActionResult> OnGetAsync(string time, string activity)
        {
            PageTitle = _localizer["PageTitle"];
            Header = _localizer["Header"];
            FilterByTime = _localizer["FilterByTime"];
            FilterByActivity = _localizer["FilterByActivity"];
            FilterButton = _localizer["FilterButton"];
            Activity = _localizer["Activity"];
            UserText = _localizer["UserText"];
            Time = _localizer["Time"];
            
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
