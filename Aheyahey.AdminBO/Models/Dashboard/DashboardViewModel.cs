namespace Aheyahey.AdminBO.Models.Dashboard;

public enum PlanLevel
{
    Free = 1,
    Standard = 2,
    Premium = 3,
    Diamond = 4
}

public enum ActivityKind
{
    Registration,
    PlanChange,
    MediaUpload
}

public sealed record KpiCard(string Title, long Value, decimal ChangePercent, string ComparedTo, string Icon, bool Highlight = false);

public sealed record PlanShare(PlanLevel Level, int Members);

public sealed record TopSong(string Title, string ArtistName, string AlbumTitle, long PlayCount, PlanLevel RequiredLevel);

public sealed record ActivityItem(ActivityKind Kind, string Title, string Detail, DateTimeOffset At);

public sealed class DashboardViewModel
{
    public required IReadOnlyList<KpiCard> Kpis { get; init; }
    public required IReadOnlyList<PlanShare> PlanShares { get; init; }
    public required TopSong TopSong { get; init; }
    public required IReadOnlyList<ActivityItem> Activities { get; init; }
    public required bool IsSample { get; init; }

    public int TotalMembers => PlanShares.Sum(x => x.Members);

    public int PaidPercent => TotalMembers == 0
        ? 0
        : (int)Math.Round(PlanShares.Where(x => x.Level != PlanLevel.Free).Sum(x => x.Members) * 100m / TotalMembers);

    public int SharePercent(PlanShare share) => TotalMembers == 0
        ? 0
        : (int)Math.Round(share.Members * 100m / TotalMembers);

    // Örnek veri: AHE-059 (yönetim istatistikleri) API ucu gelene kadar ekranı göstermek için.
    public static DashboardViewModel Sample(DateTimeOffset now) => new()
    {
        IsSample = true,
        Kpis =
        [
            new("Toplam kullanıcı", 148_920, 8.4m, "geçen aya göre", "users"),
            new("Toplam şarkı", 42_310, 3.1m, "geçen haftaya göre", "music"),
            new("Toplam sanatçı", 3_845, -1.2m, "geçen aya göre", "mic"),
            new("Bugünkü dinlenme", 892_410, 14.8m, "düne göre", "chart", Highlight: true)
        ],
        PlanShares =
        [
            new(PlanLevel.Free, 62_546),
            new(PlanLevel.Standard, 41_698),
            new(PlanLevel.Premium, 31_273),
            new(PlanLevel.Diamond, 13_403)
        ],
        TopSong = new("Kuzey Rüzgarı", "Selin Karadağ", "Kuzey Rüzgarı", 1_284_910, PlanLevel.Premium),
        Activities =
        [
            new(ActivityKind.Registration, "Yeni kayıt", "Bora Çelik, Free paketle katıldı", now.AddMinutes(-4)),
            new(ActivityKind.PlanChange, "Paket değişikliği", "Elif Karahan: Standard → Premium", now.AddMinutes(-18)),
            new(ActivityKind.MediaUpload, "Medya yüklendi", "gece_sehir_master.mp3", now.AddMinutes(-42))
        ]
    };
}
