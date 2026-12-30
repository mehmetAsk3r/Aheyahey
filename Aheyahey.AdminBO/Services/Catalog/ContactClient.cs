namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class ContactClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<object>("contacts", factory, accessor);
