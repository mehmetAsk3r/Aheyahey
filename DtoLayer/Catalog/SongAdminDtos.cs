using DtoLayer.Subscription;

namespace DtoLayer.Catalog;

public sealed record SongInput(string Title, int AlbumId, int AudioAssetId, TimeSpan Duration,
    PlanLevel RequiredLevel, List<int> GenreIds, List<int> FeaturedArtistIds);

public sealed record SongDetails(int Id, string Title, int AlbumId, int? AudioAssetId, TimeSpan Duration,
    PlanLevel RequiredLevel, List<int> GenreIds, List<int> FeaturedArtistIds);

public sealed record AlbumChoice(int Id, string Name);
