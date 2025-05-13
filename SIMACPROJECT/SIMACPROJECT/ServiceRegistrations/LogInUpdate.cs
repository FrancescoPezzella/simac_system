using System.Collections.Concurrent;
using DataAccessLayer.Data;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SIMACPROJECT.ServiceRegistrations
{
    public static class LogInUpdate
    {
        // Limited to one LogIn update per account every 10 minutes
        private static readonly ConcurrentDictionary<int, DateTime> _lastUpdates = new();
        private static readonly ConcurrentDictionary<int, object> _locks = new();
        private const int COOLDOWN_MINUTES = 10;

        public static async Task UpdateLastLoginAndLogAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated != true)
                return;

            var username = context.User.Identity.Name;
            if (string.IsNullOrWhiteSpace(username))
                return;

            var dbContext = context.RequestServices.GetRequiredService<MyDbContext>();
            var logRepository = context.RequestServices.GetRequiredService<LogRepository>();

            var account = await dbContext.Account
                .AsTracking()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (account == null)
                return;

            if (ShouldUpdate(account.Id))
            {
                account.LastLogin = DateTime.UtcNow;

                await logRepository.AddLogAsync($"User {username} logged in", account.Id);

                await dbContext.SaveChangesAsync();
                UpdateLastRecordedTime(account.Id);
            }
        }

        private static bool ShouldUpdate(int accountId)
        {
            return !_lastUpdates.TryGetValue(accountId, out var lastUpdate) ||
                   (DateTime.UtcNow - lastUpdate).TotalMinutes >= COOLDOWN_MINUTES;
        }

        private static void UpdateLastRecordedTime(int accountId)
        {
            _lastUpdates.AddOrUpdate(
                accountId,
                DateTime.UtcNow,
                (_, _) => DateTime.UtcNow);
        }
    }
}
