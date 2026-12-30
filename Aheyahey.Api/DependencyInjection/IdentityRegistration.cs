using DataAccess.Context;
using DataAccess.Identity;
using EntityLayer.Enums;
using Microsoft.AspNetCore.Identity;

namespace Aheyahey.Api.DependencyInjection;

internal static class IdentityRegistration
{
    public static IServiceCollection AddApiIdentity(this IServiceCollection services)
    {
        services.AddDataProtection();
        services.AddIdentityCore<AppUser>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 12;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireDigit = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        })
        .AddRoles<AppRole>()
        .AddEntityFrameworkStores<AheyaheyContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

        services.AddAuthorizationBuilder()
            .AddPolicy("AdminOnly", policy => policy.RequireAuthenticatedUser()
                .RequireRole(nameof(AdminRole.SuperAdmin), nameof(AdminRole.Admin)));

        return services;
    }
}
