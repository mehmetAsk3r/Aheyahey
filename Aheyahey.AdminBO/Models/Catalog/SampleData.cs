using DtoLayer.Subscription;
using Aheyahey.AdminBO.Models.Dashboard;

namespace Aheyahey.AdminBO.Models.Catalog;

// Örnek veri. Admin API uçları gelince controller'lar bu sınıf yerine API'den okuyacak.
public static class SampleData
{
    private static readonly TimeSpan Tr = TimeSpan.FromHours(3);

    public static readonly IReadOnlyList<ArtistRow> Artists =
    [
        new(1, "Selin Karadağ", "Elektronik · İstanbul", 2, 2),
        new(2, "Kerem Aksoy", "Akustik caz · İzmir", 1, 1),
        new(3, "Mavi İstasyon", "Synthwave ikilisi · Ankara", 1, 1),
        new(4, "Duru Yankı", "Henüz albüm yok", 0, 0)
    ];

    public static readonly IReadOnlyDictionary<int, string> ArtistBios = new Dictionary<int, string>
    {
        [1] = "İstanbul merkezli elektronik müzik prodüktörü ve vokalisti. Analog synth dokularını minimalist ritimlerle birleştirir.",
        [2] = "Akustik gitar ve caz armonilerini bir araya getiren İzmirli müzisyen.",
        [3] = "Seksenler esintili synthwave üreten Ankaralı ikili."
    };

    public static readonly IReadOnlyList<AlbumRow> Albums =
    [
        new(1, "Kuzey Rüzgarı", 1, "Selin Karadağ", 2025, 1),
        new(2, "Plak Yankısı", 1, "Selin Karadağ", 2026, 1),
        new(3, "Gece Şehir", 3, "Mavi İstasyon", 2026, 1),
        new(4, "Sessiz Liman", 2, "Kerem Aksoy", 2024, 1)
    ];

    public static readonly IReadOnlyList<SongRow> Songs =
    [
        new(1, "Kuzey Rüzgarı", 1, "Kuzey Rüzgarı", "Selin Karadağ", new(0, 3, 52), PlanLevel.Premium, 1_284_910),
        new(2, "Neon Yağmur", 3, "Gece Şehir", "Mavi İstasyon", new(0, 4, 18), PlanLevel.Standard, 642_190),
        new(3, "Sessiz Liman (Akustik)", 4, "Sessiz Liman", "Kerem Aksoy", new(0, 3, 15), PlanLevel.Free, 318_440),
        new(4, "Analog Rüya", 2, "Plak Yankısı", "Selin Karadağ", new(0, 5, 4), PlanLevel.Diamond, 195_820)
    ];

    public static readonly IReadOnlyList<Option> Genres =
    [
        new(1, "Elektronik"), new(2, "Akustik"), new(3, "Caz"), new(4, "Synthwave"), new(5, "Pop"), new(6, "Rock")
    ];

    public static readonly IReadOnlyList<UserRow> Users =
    [
        new(1, "Elif Karahan", "elif.karahan@ornek.com", PlanLevel.Standard, "Admin", new(2025, 3, 14)),
        new(2, "Mert Yıldırım", "mert.yildirim@ornek.com", PlanLevel.Premium, null, new(2025, 8, 2)),
        new(3, "Zeynep Arslan", "zeynep.arslan@ornek.com", PlanLevel.Diamond, null, new(2025, 11, 19)),
        new(4, "Bora Çelik", "bora.celik@ornek.com", PlanLevel.Free, null, new(2026, 12, 25))
    ];

    public static readonly IReadOnlyList<PlanChangeRow> PlanChanges =
    [
        new("Elif Karahan", PlanLevel.Standard, PlanLevel.Premium, new(2026, 12, 25, 9, 44, 0, Tr), "Deniz Kaya"),
        new("Mert Yıldırım", PlanLevel.Free, PlanLevel.Standard, new(2026, 12, 24, 18, 12, 0, Tr), "Deniz Kaya"),
        new("Zeynep Arslan", PlanLevel.Premium, PlanLevel.Diamond, new(2026, 12, 22, 14, 5, 0, Tr), "Elif Karahan")
    ];

    public static IReadOnlyList<Option> ArtistOptions => Artists.Select(a => new Option(a.Id, a.Name)).ToList();

    public static IReadOnlyList<Option> AlbumOptions =>
        Albums.Select(a => new Option(a.Id, $"{a.Title} ({a.ArtistName})")).ToList();

    public static bool Matches(string? query, params string[] fields) =>
        string.IsNullOrWhiteSpace(query) ||
        fields.Any(f => f.Contains(query.Trim(), StringComparison.CurrentCultureIgnoreCase));
}
