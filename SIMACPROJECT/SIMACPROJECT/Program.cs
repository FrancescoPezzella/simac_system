using BusinessLogicLayer.Services;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SIMACPROJECT.EmailSystem;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext")));

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

builder.Services.AddSingleton<EmailService>();
builder.Services.AddScoped<DatabaseService>();

// These are cookies
// Add authentication services
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/LogIn";
        options.LogoutPath = "/Account/LogOut"; // this doesn't exist, maybe add log out option
        options.AccessDeniedPath = "/AccessDenied";    // so people CANNOT access the /System pages
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Ensure cookies are sent only over HTTPS
        options.ExpireTimeSpan = TimeSpan.FromDays(1); // Cookie expires after 1 day
        options.SlidingExpiration = false; // DO NOT reset expiration on every request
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

app.UseAuthentication(); // was missing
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
            await db.AppUser
                .Where(u => u.Username == username)
                .ExecuteUpdateAsync(u =>
                    u.SetProperty(x => x.LastLogin, DateTime.UtcNow));
        }
    }
});

app.MapRazorPages();

app.Run();