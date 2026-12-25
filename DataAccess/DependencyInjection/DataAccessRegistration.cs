using BusinessLayer.Repositories.Catalog;
using BusinessLayer.Repositories.Communication;
using BusinessLayer.Repositories.Identity;
using BusinessLayer.Repositories.Library;
using BusinessLayer.Repositories.Licensing;
using BusinessLayer.Repositories.Management;
using BusinessLayer.Repositories.Subscription;
using DataAccess.Context;
using DataAccess.Repositories.Catalog;
using DataAccess.Repositories.Communication;
using DataAccess.Repositories.Identity;
using DataAccess.Repositories.Library;
using DataAccess.Repositories.Licensing;
using DataAccess.Repositories.Management;
using DataAccess.Repositories.Subscription;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess.DependencyInjection;

public static class DataAccessRegistration
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AheyaheyContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<ISongRepository, SongRepository>();
        services.AddScoped<IPlaylistRepository, PlaylistRepository>();
        services.AddScoped<ISubscriptionHistoryRepository, SubscriptionHistoryRepository>();
        services.AddScoped<IMusicLicenseRepository, MusicLicenseRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
        services.AddScoped<IBannerRepository, BannerRepository>();
        return services;
    }
}

