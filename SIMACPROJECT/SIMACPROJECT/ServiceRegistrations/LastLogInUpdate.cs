using System.Collections.Concurrent;
using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using Microsoft.EntityFrameworkCore;

namespace SIMACPROJECT.ServiceRegistrations
{
    public static class LastLogInUpdate
    {
        // Limited to one LogIn update per account every 5 minutes
        private static readonly ConcurrentDictionary<int, DateTime> _lastUpdates = new();
        private const int COOLDOWN_MINUTES = 5;

        public static async Task UpdateLastLoginAndLogAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated != true)
                return;

            var username = context.User.Identity.Name;
            if (string.IsNullOrWhiteSpace(username))
                return;

            var db = context.RequestServices.GetRequiredService<MyDbContext>();
            var account = await db.Account
                .AsTracking()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (account == null)
                return;

            // Check if we need to update
            if (ShouldUpdate(account.Id))
            {
                account.LastLogin = DateTime.UtcNow;

                // Create LogModel entry
                db.Log.Add(new LogModel
                {
                    Action = $"User {username} logged in",
                    LogTime = DateTime.UtcNow,
                    Account_Id = account.Id
                });

                await db.SaveChangesAsync();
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
