using BusinessLayer.Repositories.Catalog;
using BusinessLayer.Repositories.Common;
using BusinessLayer.Repositories.Communication;
using BusinessLayer.Repositories.Identity;
using BusinessLayer.Repositories.Library;
using BusinessLayer.Repositories.Licensing;
using BusinessLayer.Repositories.Management;
using BusinessLayer.Repositories.Subscription;
using DataAccess.Context;
using DataAccess.Repositories.Catalog;
using DataAccess.Repositories.Common;
using DataAccess.Repositories.Communication;
using DataAccess.Repositories.Identity;
using DataAccess.Repositories.Library;
using DataAccess.Repositories.Licensing;
using DataAccess.Repositories.Management;
using DataAccess.Repositories.Subscription;
using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Communication;
using EntityLayer.Entities.Management;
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
        services.AddCatalogCrud();
        return services;
    }

    // Explicit registrations keep Identity and user-owned records outside generic CRUD.
    private static void AddCatalogCrud(this IServiceCollection services)
    {
        services.AddScoped<IGenericRepository<Artist>, GenericRepository<Artist>>();
        services.AddScoped<IGenericRepository<Album>, GenericRepository<Album>>();
        services.AddScoped<IGenericRepository<Genre>, GenericRepository<Genre>>();
        services.AddScoped<IGenericRepository<SongGenre>, GenericRepository<SongGenre>>();
        services.AddScoped<IGenericRepository<SongArtist>, GenericRepository<SongArtist>>();
        services.AddScoped<IGenericRepository<Song>>(sp => sp.GetRequiredService<ISongRepository>());
        services.AddScoped<IGenericRepository<Banner>>(sp => sp.GetRequiredService<IBannerRepository>());
        services.AddScoped<IGenericRepository<Announcement>>(sp => sp.GetRequiredService<IAnnouncementRepository>());
    }
}

