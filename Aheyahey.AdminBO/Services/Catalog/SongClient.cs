using DtoLayer.Catalog;

namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class SongClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<SongInput>("songs", factory, accessor);
