using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SIMACPROJECT.Data;
using SIMACPROJECT.ModelsHere.WrongStuff;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<MyDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext")));
//builder.Services.AddSingleton<UserManager>();
builder.Services.AddSingleton<RoleManager>();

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

app.UseAuthorization();

app.MapRazorPages();

app.Run();