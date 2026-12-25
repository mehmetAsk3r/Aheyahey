using System.ComponentModel.DataAnnotations;

namespace DtoLayer.Identity;

[System.Text.Json.Serialization.JsonUnmappedMemberHandling(System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow)]
public sealed class RegisterDto
{
    [Required, MaxLength(100)] public required string FirstName { get; init; }
    [Required, MaxLength(100)] public required string LastName { get; init; }
    [Required, StringLength(64, MinimumLength = 3), RegularExpression(@"[a-zA-Z0-9._-]+")]
    public required string UserName { get; init; }
    [Required, EmailAddress, MaxLength(256)] public required string Email { get; init; }
    [Required, StringLength(128, MinimumLength = 12)] public required string Password { get; init; }
    [Required, Compare(nameof(Password))] public required string ConfirmPassword { get; init; }
    [Required, MaxLength(16)] public required string Subscription { get; init; }
}