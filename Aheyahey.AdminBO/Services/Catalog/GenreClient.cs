using DtoLayer.Catalog;

namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class GenreClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<GenreInput>("genres", factory, accessor);
