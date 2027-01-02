using DtoLayer.Subscription;
using System.Globalization;

namespace Aheyahey.WebUI.Models;

public sealed record ProfileMenu(ListenerProfile? Listener = null, bool Unavailable = false);

public sealed record ListenerProfile(string UserName, string? DisplayName, string[] Roles)
{
    public string Name => string.IsNullOrWhiteSpace(DisplayName) ? UserName : DisplayName;

    public string Initials => string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Take(2).Select(s => StringInfo.GetNextTextElement(s))).ToUpper(CultureInfo.GetCultureInfo("tr-TR"));

    public string? Plan
    {
        get
        {
            var plans = Enum.GetNames<PlanLevel>().Intersect(Roles, StringComparer.Ordinal).ToArray();
            return plans.Length == 1 ? plans[0] : null;
        }
    }
}
