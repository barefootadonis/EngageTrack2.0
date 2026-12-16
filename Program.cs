using EngageTrack.Data;
using EngageTrack.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets(
        "de7bfba3-4b2d-4efb-9253-9de6dd3d0a2a");

    builder.Configuration.AddEnvironmentVariables();
}

builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ApplicationDbContext>();

// MySQL DB Connection
string _GetConnStringName = builder.Configuration.GetConnectionString("DefaultConnectionMySQL");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(_GetConnStringName,
        ServerVersion.AutoDetect(_GetConnStringName)));

builder.Services.AddScoped<CurrentStudent>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<InactivityTriggerService>();

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "EngageTrack.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

var defaultController = app.Environment.IsDevelopment()
    ? "MockLogin"
    : "Home";

app.MapControllerRoute(
    name: "default",
    pattern: $"{{controller={defaultController}}}/{{action=Index}}/{{id?}}")
    .WithStaticAssets();

app.Run();

public partial class Program
{
}