namespace Aheyahey.Shared;

public sealed class ApiConnection(IHttpClientFactory factory)
{
    public const string ClientName = "AheyaheyApi";

    public static void Register(WebApplicationBuilder builder)
    {
        var address = builder.Configuration["Api:BaseUrl"];
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0 ||
            uri.Query.Length != 0 || uri.Fragment.Length != 0 || !uri.AbsolutePath.EndsWith('/'))
            throw new InvalidOperationException("Api:BaseUrl sonu / ile biten bir HTTPS adresi olmalıdır.");

        builder.Services.AddHttpClient(ClientName, client => client.BaseAddress = uri)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = false,
                AllowAutoRedirect = false
            });
        builder.Services.AddScoped<ApiConnection>();
    }

    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));
        using var client = factory.CreateClient(ClientName);
        try
        {
            using var response = await client.GetAsync("health", timeout.Token);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    public static void MapProbe(WebApplication app)
    {
        app.MapGet("/health/api", async (ApiConnection api, CancellationToken ct) =>
            await api.IsAvailableAsync(ct)
                ? Results.Text("API bağlantısı hazır.")
                : Results.Text("API bağlantısı kurulamadı.", statusCode: 503)).AllowAnonymous();
    }
}
