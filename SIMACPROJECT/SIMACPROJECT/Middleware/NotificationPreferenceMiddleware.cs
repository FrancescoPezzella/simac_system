namespace SIMACPROJECT.Middleware
{
    public class NotificationPreferenceMiddleware
    {
        private readonly RequestDelegate _next;

        public NotificationPreferenceMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            BusinessLogicLayer.Services.UserService userService)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var profile = await userService.GetUserProfileAsync(context.User.Identity.Name);
                context.Items["PushNotificationsEnabled"] = profile?.PushNotifications ?? false;
            }

            await _next(context);
        }
    }
}
