using Aheyahey.AdminBO.Services.Identity;
using Aheyahey.Shared;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.DependencyInjection;

public static class AdminRegistration
{
    public static void AddAdminServices(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        services.AddControllersWithViews(options =>
        {
            options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            options.Filters.Add(new ResponseCacheAttribute { NoStore = true, Location = ResponseCacheLocation.None });
        });
        services.AddSingleton(TimeProvider.System);
        ApiConnection.Register(builder);
        services.AddHttpContextAccessor();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.ArtistClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.GenreClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Identity.MemberClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Management.DashboardClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.SongClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.MediaClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.SettingsClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.PublishingClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.ContactClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.LicenseClient>();
        services.AddScoped<Aheyahey.AdminBO.Services.Catalog.AlbumClient>();
        services.AddScoped<AdminAuthClient>();
        services.AddScoped<AdminCookieEvents>();
        services.AddAntiforgery(options =>
        {
            options.Cookie.Name = "__Host-Aheyahey.AdminBO.Csrf";
            options.Cookie.Path = "/";
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "__Host-Aheyahey.AdminBO";
                options.Cookie.Path = "/";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.LoginPath = "/Auth/Login";
                options.AccessDeniedPath = "/Auth/AccessDenied";
                options.SlidingExpiration = false;
                options.EventsType = typeof(AdminCookieEvents);
            });

        var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser()
            .RequireRole("Admin", "SuperAdmin").Build();
        services.AddAuthorizationBuilder()
            .AddPolicy("AdminOnly", policy)
            .SetDefaultPolicy(policy)
            .SetFallbackPolicy(policy);
    }
}