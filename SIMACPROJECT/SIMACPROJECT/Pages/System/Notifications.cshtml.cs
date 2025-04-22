using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;

namespace SIMACPROJECT.Pages.System
{
    public class NotificationsModel : PageModel
    {
        private readonly NotificationService _notificationService;
        public List<Notification> Notifications { get; set; } = new();
        public DateTime? DateFilter { get; set; }

        public NotificationsModel(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public void OnGet(DateTime? dateFilter)
        {
            DateFilter = dateFilter;
            var all = _notificationService.GetAll();
            Notifications = dateFilter.HasValue
                ? all.Where(n => n.Timestamp.Date == dateFilter.Value.Date).ToList()
                : all;
        }
    }
}
