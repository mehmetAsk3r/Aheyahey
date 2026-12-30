using System.ComponentModel.DataAnnotations;

namespace DtoLayer.Identity;

public sealed record AdminChallenge(string Ticket, string? SetupUri);
public sealed record AdminProof([Required, MaxLength(128)] string Ticket,
    [Required, MaxLength(48)] string Code);
public sealed record AdminLoginResult(TokenResponseDto Tokens, string[] RecoveryCodes);
