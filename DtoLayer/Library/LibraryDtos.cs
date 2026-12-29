using System.ComponentModel.DataAnnotations;
using DtoLayer.Common;
using DtoLayer.Subscription;

namespace DtoLayer.Library;

public sealed record PlaylistInput([Required, StringLength(150)] string Name);
public sealed record PlaylistOrder([Required] int[] SongIds);
public sealed record PlaylistDetails(int Id, string Name, PageResult<LibraryTrack> Tracks);
public sealed record LibraryTrack(int SongId, string Title, string ArtistName, string AlbumTitle,
    TimeSpan Duration, PlanLevel RequiredLevel, DateTimeOffset? RecordedAt, int? Position);
