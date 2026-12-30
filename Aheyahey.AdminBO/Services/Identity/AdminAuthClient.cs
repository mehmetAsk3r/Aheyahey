using System.Net;
using System.Net.Http.Headers;
using Aheyahey.Shared;
using DtoLayer.Identity;

namespace Aheyahey.AdminBO.Services.Identity;

public sealed class AdminAuthClient(IHttpClientFactory factory)
{
    private HttpClient CreateClient()
    {
        var client = factory.CreateClient(ApiConnection.ClientName);
        client.Timeout = TimeSpan.FromSeconds(6);
        return client;
    }

    public Task<AdminChallenge?> BeginAsync(LoginDto model, CancellationToken ct) =>
        PostAsync<AdminChallenge>("start", model, ct);

    public Task<AdminLoginResult?> VerifyAsync(AdminProof proof, CancellationToken ct) =>
        PostAsync<AdminLoginResult>("verify", proof, ct);

    private async Task<T?> PostAsync<T>(string action, object model, CancellationToken ct) where T : class
    {
        using var client = CreateClient();
        using var result = await client.PostAsJsonAsync("api/auth/admin/" + action, model, ct);
        if (result.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
            return null;

        result.EnsureSuccessStatusCode();
        return await result.Content.ReadFromJsonAsync<T>(ct);
    }

    public async Task<AdminSessionDto?> SessionAsync(string token, CancellationToken ct)
    {
        using var client = CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/auth/admin-session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var result = await client.SendAsync(request, ct);
        if (result.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            return null;

        result.EnsureSuccessStatusCode();
        return await result.Content.ReadFromJsonAsync<AdminSessionDto>(ct);
    }

    public async Task LogoutAsync(string token, CancellationToken ct)
    {
        using var client = CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/logout");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var result = await client.SendAsync(request, ct);
        if (result.StatusCode != HttpStatusCode.Unauthorized)
            result.EnsureSuccessStatusCode();
    }
}