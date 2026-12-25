using DtoLayer.Subscription;

namespace DtoLayer.Management;

public sealed record PackageCount(PlanLevel Level, int Members);
public sealed record DailyPlays(DateOnly Day, long Count);
public sealed record PopularSong(int Id, string Title, string ArtistName, string AlbumTitle, long PlayCount, PlanLevel RequiredLevel);
public sealed record DashboardActivity(string Detail, DateTimeOffset At);
public sealed record DashboardDto(DateTimeOffset AsOf, int Users, int Artists, int Albums, int Songs,
    List<PackageCount> PlanShares, List<DailyPlays> Week, List<PopularSong> TopSongs,
    List<DashboardActivity> Registrations, List<DashboardActivity> Uploads, List<DashboardActivity> Actions);
