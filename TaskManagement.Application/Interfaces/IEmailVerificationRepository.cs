using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IEmailVerificationRepository
{
    Task AddAsync(int userId, string TokenHash, DateTime expiresAt, CancellationToken cancellationToken = default);
    Task<EmailVerificationTokenDto?> GetValidTokenByHashAsync(string tokenHash, DateTime currentTime, CancellationToken cancellationToken = default);
    Task RevokeActiveTokensAsync(int userId, DateTime usedAt, CancellationToken cancellationToken = default);
    Task<bool> MarkAsUsedAsync(int tokenId, DateTime usedAt, CancellationToken cancellationToken = default);
}