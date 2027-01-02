using DtoLayer.Subscription;

namespace DtoLayer.Catalog;

public sealed record SongAccessDto(PlanLevel? Current, string? Title, PlanLevel? Required, bool CanPlay);
