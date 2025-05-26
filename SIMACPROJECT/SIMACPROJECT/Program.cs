using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.EmailServices;
using DataAccessLayer.Data;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Repositories;
using DiplomacyBoardgame.ProgramExtensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SIMACPROJECT.BackgroundServices;
using SIMACPROJECT.Middleware;
using SIMACPROJECT.ServiceRegistrations;

var builder = WebApplication.CreateBuilder(args);

var supportedCultures = new[] { "en", "nl", "ro" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

localizationOptions.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());

var configuration = builder.Configuration;

builder.Services.AddRazorPages()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext")));

// Localization
builder.Services.AddHttpClient();
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllers();
builder.Services.AddStubApiClients(configuration);
// Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<ISystemMetricsProvider, SystemMetricsProvider>();
builder.Services.AddSingleton<EmailService>();
builder.Services.AddScoped<NotificationService>();
// History
builder.Services.AddHostedService<LogGenerationBackgroundService>();
builder.Services.AddScoped<HistoryService>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<ILogRepository, LogRepository>();
// Roles
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();
builder.Services.AddScoped<RoleBasedNavService>();
// Sign Up
builder.Services.AddScoped<SignUpService>();
builder.Services.AddScoped<ISignUpRepository, SignUpRepository>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<CpuUsageService>(client =>
{
    var baseUrl = configuration["StubApi:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl!);
});

// Repositories
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<EmailRepository>();


// Authentication services aka Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Camis.AuthCookie";
        options.LoginPath = "/Account/LogIn";
        options.Cookie.HttpOnly = true;     // Doesn't let javascript to read
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Ensure cookies are sent only over HTTPS
        options.Cookie.SameSite = SameSiteMode.Lax;     // improves security - helps mitigate CSRF attacks - while still allowing reasonable cross-site usage
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true; // Enhance UX - don't log out users who are actively working
    });

var app = builder.Build();

// ===== Middleware Pipeline =====
app.UseRequestLocalization(localizationOptions);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Updates the LogIn time of authenticated users and logs it
app.Use(async (context, next) =>
{
    await next();
    await LogInUpdate.UpdateLastLoginAndLogAsync(context);
});

// Pop-Ups
app.MapGet("/api/notifications/random", (NotificationService svc) =>
    svc.GetRandomNotification());

app.MapGet("/api/notifications/interval", (NotificationService svc) =>
    svc.GetRandomInterval());

app.UseMiddleware<NotificationPreferenceMiddleware>();

app.MapRazorPages();

app.MapControllers();

app.Run();