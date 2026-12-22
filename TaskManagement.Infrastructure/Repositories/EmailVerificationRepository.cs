using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.Infrastructure.Repositories;

public class EmailVerificationRepository(AppDbContext context): IEmailVerificationRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(int userId, string tokenHash, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        var token = new EmailVerificationToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow
        };

        _context.EmailVerificationTokens.Add(token);
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task<EmailVerificationTokenDto?> GetValidTokenByHashAsync(string TokenHash, DateTime currentTime, CancellationToken cancellationToken = default)
    {
        return await _context.EmailVerificationTokens
                                .AsNoTracking()
                                .Where(t => t.TokenHash == TokenHash &&
                                            t.ExpiresAt > currentTime &&
                                            t.UsedAt == null &&
                                            t.RevokedAt == null)
                                .Select(t => new EmailVerificationTokenDto(
                                                    t.TokenId,
                                                    t.UserId,
                                                    t.TokenHash,
                                                    t.ExpiresAt,
                                                    t.CreatedAt,
                                                    t.UsedAt,
                                                    t.RevokedAt
                                ))
                                .SingleOrDefaultAsync(cancellationToken);
    }
    public async Task RevokeActiveTokensAsync(int userId, DateTime revokedAt, CancellationToken cancellationToken = default)
    {
        await _context.EmailVerificationTokens
                        .Where(t => t.UserId == userId &&
                                    t.UsedAt == null &&
                                    t.RevokedAt == null)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.RevokedAt, revokedAt));
    }
    public async Task<bool> MarkAsUsedAsync(int tokenId, DateTime usedAt, CancellationToken cancellationToken = default)
    {
        var affectedRows = await _context.EmailVerificationTokens
                                            .Where(t => 
                                                    t.TokenId == tokenId &&
                                                    t.TokenHash == null &&
                                                    t.RevokedAt == null &&
                                                    t.ExpiresAt > usedAt)
                                            .ExecuteUpdateAsync(
                                                setters => setters.SetProperty(t => t.UsedAt, usedAt), cancellationToken
                                            );

        return affectedRows == 1;
    }
    public async Task<bool> CompleteEmailVerificationAsync(int tokenId, int userId, string passwordSetupTokenHash, DateTime currentTime, DateTime passwordSetupTokenExpiry, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        var tokenUpdated = await _context.EmailVerificationTokens
                                            .Where(t => t.TokenId == tokenId &&
                                                        t.UserId == userId &&
                                                        t.ExpiresAt > currentTime &&
                                                        t.UsedAt == null &&
                                                        t.RevokedAt == null)
                                            .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.UsedAt, currentTime), cancellationToken);
    
        if(tokenUpdated != 1)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        // token updated so user now gets marked as his email is verified
        var userUpdated = await _context.Users.Where(u => u.UserId == userId &&
                                                          u.IsActive &&
                                                          !u.IsEmailVerified &&
                                                          u.PasswordHash == null)
                                               .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.IsEmailVerified, true), cancellationToken);

        if(userUpdated != 1)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        // creating password setup tokens.
        var passwordSetupToken = new PasswordSetupToken
        {
            UserId = userId,
            TokenHash = passwordSetupTokenHash,
            CreatedAt = currentTime,
            ExpiresAt = passwordSetupTokenExpiry
        };

        _context.PasswordSetupTokens.Add(passwordSetupToken);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}