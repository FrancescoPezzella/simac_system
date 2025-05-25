using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace DiplomacyBoardgame.ProgramExtensions
{
    public static class LocalizationExtensions
    {
        public const string PreferredLanguageCookieName = "LanguagePreference";

        public static IServiceCollection AddCustomLocalization(this IServiceCollection services)
        {
            services.AddLocalization(options =>
            {
                options.ResourcesPath = "Resources";
            });

            services.Configure<RequestLocalizationOptions>(options =>
            {
                const string defaultCulture = "en";

                var supportedCultures = new[]
                {
                    new CultureInfo(defaultCulture),
                    new CultureInfo("ro"),
                     new CultureInfo("nl")
                };

                options.DefaultRequestCulture = new RequestCulture(defaultCulture);
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;

                var cookieProvider = options.RequestCultureProviders
                    .OfType<CookieRequestCultureProvider>()
                    .FirstOrDefault();

                if (cookieProvider != null)
                {
                    cookieProvider.CookieName = PreferredLanguageCookieName;
                }
            });

            return services;
        }
    }
}
