using DtoLayer.Catalog;

namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class ArtistClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<ArtistInput>("artists", factory, accessor);

public sealed class AlbumClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<AlbumInput>("albums", factory, accessor);
