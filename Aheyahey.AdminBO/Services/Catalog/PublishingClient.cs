namespace Aheyahey.AdminBO.Services.Catalog;

public sealed class PublishingClient(IHttpClientFactory factory, IHttpContextAccessor accessor)
    : CatalogClient<object>("publishing", factory, accessor);
