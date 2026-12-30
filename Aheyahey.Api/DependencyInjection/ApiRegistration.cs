using BusinessLayer.Services.Catalog;
using BusinessLayer.Services.Communication;
using BusinessLayer.Services.Identity;
using BusinessLayer.Services.Library;
using BusinessLayer.Services.Licensing;
using BusinessLayer.Services.Management;
using BusinessLayer.Services.Subscription;
using DataAccess.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;

namespace Aheyahey.Api.DependencyInjection;

public static class ApiRegistration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccess(configuration.GetConnectionString("AheyaheyDb")
            ?? throw new InvalidOperationException("AheyaheyDb bağlantı ayarı bulunamadı."));

        services.AddInfrastructure();
        services.AddSingleton<Aheyahey.Api.Security.PlaybackSessions>();
        services.AddHealthChecks();
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                };
                return Task.CompletedTask;
            });
            options.AddOperationTransformer((operation, context, _) =>
            {
                var metadata = context.Description.ActionDescriptor.EndpointMetadata;
                if (metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any())
                {
                    operation.Security.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        }] = Array.Empty<string>()
                    });
                }
                return Task.CompletedTask;
            });
        });
        services.AddApiIdentity();
        services.AddJwtServices(configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<IGenreService, GenreService>();
        services.AddScoped<SongAdminService>();
        services.AddScoped<BusinessLayer.Services.Media.MediaService>();
        services.AddScoped<IAlbumService, AlbumService>();
        services.AddScoped<DiscoveryService>();
        services.AddScoped<ISongService, SongService>();
        services.AddScoped<ILibraryService, LibraryService>();
        services.AddScoped<IPlaylistService, PlaylistService>();
        services.AddScoped<ISubscriptionHistoryService, SubscriptionHistoryService>();
        services.AddScoped<MemberService>();
        services.AddScoped<BusinessLayer.Services.Management.DashboardService>();
        services.AddScoped<BusinessLayer.Services.Management.SettingsService>();
        services.AddScoped<IMusicLicenseService, MusicLicenseService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAnnouncementService, AnnouncementService>();
        services.AddScoped<PublishingService>();
        services.AddScoped<ContactService>();
        services.AddScoped<IBannerService, BannerService>();
        return services;
    }
}
