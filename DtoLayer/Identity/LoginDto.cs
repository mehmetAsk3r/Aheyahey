using System.ComponentModel.DataAnnotations;

namespace DtoLayer.Identity;

public sealed class LoginDto
{
    [Required, MaxLength(256)] public required string UserNameOrEmail { get; init; }
    [Required, MaxLength(128)] public required string Password { get; init; }
}