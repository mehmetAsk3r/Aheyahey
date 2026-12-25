using DtoLayer.Subscription;
using Microsoft.AspNetCore.Authorization;

namespace Aheyahey.Api.Authorization;

public sealed record ListenRequirement(PlanLevel? Minimum = null) : IAuthorizationRequirement
{
    public const string TrackPolicy = "CanListenSong";
}