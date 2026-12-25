using BusinessLayer.Repositories.Identity;

namespace BusinessLayer.Services.Identity;

public interface ITokenService
{
    string Create(Account account, long sessionId, DateTimeOffset now, DateTimeOffset expiresAt);
}