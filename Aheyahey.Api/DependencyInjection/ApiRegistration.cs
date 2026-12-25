using BusinessLayer.Services.Catalog;
using BusinessLayer.Services.Communication;
using BusinessLayer.Services.Identity;
using BusinessLayer.Services.Library;
using BusinessLayer.Services.Licensing;
using BusinessLayer.Services.Management;
using BusinessLayer.Services.Subscription;
using DataAccess.DependencyInjection;

namespace Aheyahey.Api.DependencyInjection;

public static class ApiRegistration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccess(configuration.GetConnectionString("AheyaheyDb")
            ?? throw new InvalidOperationException("AheyaheyDb bağlantı ayarı bulunamadı."));

        services.AddControllers();
        services.AddHealthChecks();
        services.AddOpenApi();
        services.AddApiIdentity();
        services.AddJwtServices(configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ISongService, SongService>();
        services.AddScoped<IPlaylistService, PlaylistService>();
        services.AddScoped<ISubscriptionHistoryService, SubscriptionHistoryService>();
        services.AddScoped<IMusicLicenseService, MusicLicenseService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAnnouncementService, AnnouncementService>();
        services.AddScoped<IBannerService, BannerService>();
        return services;
    }
}
