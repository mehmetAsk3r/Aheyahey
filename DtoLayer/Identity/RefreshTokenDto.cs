using System.ComponentModel.DataAnnotations;

namespace DtoLayer.Identity;

public sealed class RefreshTokenDto
{
    [Required, MaxLength(128)] public required string RefreshToken { get; init; }
}