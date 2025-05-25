using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.EmailServices;
using DataAccessLayer.Data;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization(options => {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(type);
    });

builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext")));

// API stubbing
builder.Services.AddHttpClient();
builder.Services.AddControllers();

// Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddSingleton<EmailService>();
builder.Services.AddSingleton<StatusMockDataService>();

// Roles
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();

// Sign Up
builder.Services.AddScoped<SignUpService>();
builder.Services.AddScoped<ISignUpRepository, SignUpRepository>();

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

// Authentication services
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/LogIn";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "en", "nl" };
    options.SetDefaultCulture("en")
        .AddSupportedCultures(supportedCultures)
        .AddSupportedUICultures(supportedCultures);

    options.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("nl")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders = new[] { new CookieRequestCultureProvider() }
});

app.UseAuthentication();
app.UseAuthorization();

// Language endpoint
app.MapGet("/SetLanguage", (string culture, string returnUrl, HttpContext context) =>
{
    context.Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
        new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
    );

    return Results.LocalRedirect(returnUrl);
});

// Last login update middleware
app.Use(async (context, next) =>
{
    await next();

    if (context.User.Identity?.IsAuthenticated == true)
    {
        var db = context.RequestServices.GetRequiredService<MyDbContext>();
        var username = context.User.Identity.Name;

        if (!string.IsNullOrEmpty(username))
        {
            await db.Account
                .Where(u => u.Username == username)
                .ExecuteUpdateAsync(u =>
                    u.SetProperty(x => x.LastLogin, DateTime.UtcNow));
        }
    }
});

app.MapRazorPages();
app.MapControllers();

app.Run();