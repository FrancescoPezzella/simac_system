using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.EmailServices;
using DataAccessLayer.Data;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SIMACPROJECT.Hubs;
using SIMACPROJECT.Services;
using SIMACPROJECT.ServiceRegistrations;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddRazorPages();
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext")));

// API stubbing
builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services.AddStubApiClients(configuration);
// Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddSingleton<EmailService>();
// Roles
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
// Sign Up
builder.Services.AddScoped<SignUpService>();
builder.Services.AddScoped<ISignUpRepository, SignUpRepository>();


//builder.Services.AddSingleton<NotificationService>();
//builder.Services.AddSignalR();
//builder.Services.AddScoped<INotificationBroadcaster, SignalRNotificationBroadcaster>();
//builder.Services.AddScoped<NotificationService>();
//builder.Services.AddHostedService<FixedNotificationService>(); // Register the hosted service
builder.Services.AddSignalR(); // Register SignalR
//builder.Services.AddHostedService<FixedNotificationService>(); // Register the hosted service
builder.Services.AddSingleton<INotificationBroadcaster, SignalRNotificationBroadcaster>(); // Add your broadcaster service
builder.Services.AddSingleton<NotificationService>(); // Register the NotificationService (handles adding and broadcasting notifications)


var configuration = builder.Configuration;

builder.Services.AddHttpClient<CpuUsageService>(client =>
{
    var baseUrl = configuration["StubApi:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl!);
});

// Repositories
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<LogRepository>();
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

// If user has cookies, still updates Last Login time
app.Use(async (context, next) =>
{
    await next();

    // Only proceed if user is authenticated aka Cookies
    if (context.User.Identity?.IsAuthenticated == true)
    {
        var db = context.RequestServices.GetRequiredService<MyDbContext>();
        var username = context.User.Identity.Name;

        if (!string.IsNullOrEmpty(username))
        {
            // Simple update without any time checks
            await db.Account
                .Where(u => u.Username == username)
                .ExecuteUpdateAsync(u =>
                    u.SetProperty(x => x.LastLogin, DateTime.UtcNow));
        }
    }
});

app.MapRazorPages();
app.MapHub<NotificationHub>("/notificationHub");

app.MapControllers();

app.Run();