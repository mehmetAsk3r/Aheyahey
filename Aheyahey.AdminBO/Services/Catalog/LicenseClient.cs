using DtoLayer.Licensing;

namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class LicenseClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<LicenseInput>("licenses", factory, accessor);
