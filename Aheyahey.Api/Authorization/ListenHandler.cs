using DtoLayer.Catalog;
using DtoLayer.Subscription;
using Microsoft.AspNetCore.Authorization;

namespace Aheyahey.Api.Authorization;

public sealed class ListenHandler : AuthorizationHandler<ListenRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ListenRequirement requirement)
    {
        var minimum = requirement.Minimum;
        if (context.Resource is SongDto song)
        {
            if (!Enum.IsDefined(song.RequiredLevel))
                return Task.CompletedTask;
            if (minimum is null || song.RequiredLevel > minimum.Value)
                minimum = song.RequiredLevel;
        }

        if (minimum is null || !Enum.IsDefined(minimum.Value))
            return Task.CompletedTask;

        var subscriptions = Enum.GetValues<PlanLevel>()
            .Where(level => context.User.IsInRole(level.ToString())).ToArray();
        if (subscriptions.Length == 1 && subscriptions[0] >= minimum.Value)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}