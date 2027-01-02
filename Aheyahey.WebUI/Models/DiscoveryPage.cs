using DtoLayer.Catalog;
using DtoLayer.Subscription;

namespace Aheyahey.WebUI.Models;

public sealed record DiscoveryPage(List<SongDto> Songs, int Total, int Page, int Pages,
    string? Query, PlanLevel? Plan, SongSort Sort, bool Offline = false, bool Authenticated = false)
{
    public string ActionFor(SongDto song) =>
        !Authenticated ? "login" : song.CanPlay == true ? "play" : "locked";

    public bool Filtered => Plan != null || !string.IsNullOrEmpty(Query);
}

