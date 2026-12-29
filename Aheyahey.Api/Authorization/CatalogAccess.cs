using System.Security.Claims;
using DtoLayer.Catalog;
using Microsoft.AspNetCore.Authorization;

namespace Aheyahey.Api.Authorization;

internal static class CatalogAccess
{
    internal static async Task MarkPlayableAsync(this IAuthorizationService authorization,
        ClaimsPrincipal user, IReadOnlyList<SongDto> tracks)
    {
        foreach (var track in tracks)
            track.CanPlay = (await authorization.AuthorizeAsync(user, track, ListenRequirement.TrackPolicy)).Succeeded;
    }
}
