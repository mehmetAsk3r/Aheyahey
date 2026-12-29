using Aheyahey.Api.Authorization;
using Aheyahey.Api.ExceptionHandlers;
using Aheyahey.Api.Filters;
using BusinessLayer.ValidationRules.Common;
using BusinessLayer.ValidationRules.Identity;
using DtoLayer.Common;
using DtoLayer.Identity;
using DtoLayer.Subscription;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace Aheyahey.Api.DependencyInjection;

internal static class ApiInfrastructure
{
    internal static void AddInfrastructure(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddScoped<IValidator<DtoLayer.Catalog.ArtistInput>, BusinessLayer.ValidationRules.Catalog.ArtistValidator>();
        services.AddScoped<IValidator<DtoLayer.Catalog.GenreInput>, BusinessLayer.ValidationRules.Catalog.GenreValidator>();
        services.AddScoped<IValidator<DtoLayer.Catalog.SongInput>, BusinessLayer.ValidationRules.Catalog.SongInputValidator>();
        services.AddScoped<IValidator<DtoLayer.Catalog.AlbumInput>, BusinessLayer.ValidationRules.Catalog.AlbumValidator>();
        services.AddScoped<IValidator<PageRequest>, PageRequestValidator>();
        services.AddScoped<IValidator<RegisterDto>, RegisterValidator>();
        services.AddControllers(options => options.Filters.Add<ValidationFilter>())
            .AddJsonOptions(options => options.JsonSerializerOptions.UnmappedMemberHandling =
                System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow);

        services.AddSingleton<IAuthorizationHandler, ListenHandler>();
        var policies = services.AddAuthorizationBuilder();
        policies.AddPolicy(ListenRequirement.TrackPolicy, policy =>
            policy.RequireAuthenticatedUser().AddRequirements(new ListenRequirement()));
        foreach (var level in Enum.GetValues<PlanLevel>())
            policies.AddPolicy($"CanListen{level}", policy =>
                policy.RequireAuthenticatedUser().AddRequirements(new ListenRequirement(level)));
    }
}