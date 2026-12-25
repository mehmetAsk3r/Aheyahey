namespace DtoLayer.Identity;

public sealed class TokenResponseDto
{
    public required string AccessToken { get; init; }
    public required DateTimeOffset AccessExpiresAt { get; init; }
    public required string RefreshToken { get; init; }
    public required DateTimeOffset RefreshExpiresAt { get; init; }
}