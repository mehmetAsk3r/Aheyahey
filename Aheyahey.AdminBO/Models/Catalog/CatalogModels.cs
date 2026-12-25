using System.ComponentModel.DataAnnotations;
using Aheyahey.AdminBO.Models.Dashboard;

namespace Aheyahey.AdminBO.Models.Catalog;

// Liste satırları. Alanlar EntityLayer'daki Artist / Album / Song ile aynı adları taşır.
public sealed record ArtistRow(int Id, string Name, string Note, int AlbumCount, int SongCount);
public sealed record AlbumRow(int Id, string Title, int ArtistId, string ArtistName, int? ReleaseYear, int SongCount);
public sealed record SongRow(int Id, string Title, int AlbumId, string AlbumTitle, string ArtistName,
    TimeSpan Duration, PlanLevel RequiredLevel, long PlayCount);
public sealed record UserRow(int Id, string FullName, string Email, PlanLevel Plan, string? AdminRole, DateOnly RegisteredAt);
public sealed record PlanChangeRow(string UserName, PlanLevel From, PlanLevel To, DateTimeOffset At, string ChangedBy);
public sealed record Option(int Id, string Text);

public sealed record ListPage<T>(IReadOnlyList<T> Items, int Total, string? Query, PlanLevel? Plan = null, int? AlbumId = null)
{
    public bool IsFiltered => !string.IsNullOrWhiteSpace(Query) || Plan is not null || AlbumId is not null;
}

public sealed record EmptyState(string Icon, string Title, string Text, string? ActionText = null, string? ActionUrl = null);

public sealed class ArtistForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Sanatçı adı boş bırakılamaz."), StringLength(150)]
    public string Name { get; set; } = "";

    [StringLength(2000)]
    public string? Bio { get; set; }

    public string? ImageUrl { get; set; }
}

public sealed class AlbumForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Albüm adı boş bırakılamaz."), StringLength(200)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Bir sanatçı seçin.")]
    public int? ArtistId { get; set; }

    [Range(1900, 2100, ErrorMessage = "Geçerli bir yıl girin.")]
    public int? ReleaseYear { get; set; }

    public string? CoverImageUrl { get; set; }
    public IReadOnlyList<Option> Artists { get; set; } = [];
}

public sealed class SongForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Şarkı adı boş bırakılamaz."), StringLength(200)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Bir albüm seçin.")]
    public int? AlbumId { get; set; }

    [Required(ErrorMessage = "Süre girin."), RegularExpression(@"^\d{1,2}:[0-5]\d$", ErrorMessage = "Geçerli bir süre girin (ör. 03:45).")]
    public string Duration { get; set; } = "";

    public string? AudioUrl { get; set; }
    public PlanLevel RequiredLevel { get; set; } = PlanLevel.Free;
    public List<int> GenreIds { get; set; } = [];
    public List<int> FeaturedArtistIds { get; set; } = [];

    public IReadOnlyList<Option> Albums { get; set; } = [];
    public IReadOnlyList<Option> Genres { get; set; } = [];
    public IReadOnlyList<Option> Artists { get; set; } = [];
}

public sealed record ChangePlanPage(UserRow User, PlanLevel Target);
