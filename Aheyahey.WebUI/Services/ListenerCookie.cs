using System.Net.Http.Headers;

namespace Aheyahey.WebUI.Services;

internal static class ListenerCookie
{
    internal const string Name = "__Host-Aheyahey.Listener";

    internal static bool Attach(HttpClient client, HttpContext? context)
    {
        if (context == null || !context.Request.Cookies.TryGetValue(Name, out var jwt) ||
            string.IsNullOrEmpty(jwt) || jwt.Length > 8192 ||
            !jwt.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_')) return false;

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
        return true;
    }
}
