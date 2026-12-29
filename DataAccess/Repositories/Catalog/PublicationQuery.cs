using EntityLayer.Entities.Catalog;
using EntityLayer.Enums;

namespace DataAccess.Repositories.Catalog;

internal static class PublicationQuery
{
    internal static IQueryable<Song> PublishedOnly(this IQueryable<Song> songs) =>
        songs.Where(s => s.AudioAsset != null && s.AudioAsset.MediaType == MediaType.Audio &&
            s.AudioAsset.License != null && s.AudioAsset.License.ApprovedAt != null &&
            s.AudioAsset.License.ApprovedById != null);
}
