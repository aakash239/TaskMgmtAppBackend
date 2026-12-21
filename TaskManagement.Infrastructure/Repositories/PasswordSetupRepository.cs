using Microsoft.EntityFrameworkCore;
using Taskmanagement.Application.Interfaces;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class PasswordSetupRepository(AppDbContext context) : IPasswordSetupRepository
{
    private readonly AppDbContext _context = context;
    public async Task<bool> CompletePasswordSetupAsync(string tokenHash, string passwordHash, DateTime currentTime, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var token = await _context.PasswordSetupTokens
                                    .Where(t => t.TokenHash == tokenHash &&
                                                t.ExpiresAt > currentTime &&
                                                t.UsedAt == null &&
                                                t.RevokedAt == null)
                                    .Select(t => new {t.TokenId, t.UserId})
                                    .SingleOrDefaultAsync(cancellationToken);
        
        if(token is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        var tokenUpdated = await _context.PasswordSetupTokens
                                            .Where(t => t.TokenId == token.TokenId &&
                                                        t.UsedAt == null &&
                                                        t.RevokedAt == null &&
                                                        t.ExpiresAt > currentTime)
                                            .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.UsedAt, currentTime), cancellationToken);
        if(tokenUpdated != 1)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        } 

        var userUpdated = await _context.Users.Where(u => u.UserId == token.UserId &&
                                                          u.IsActive &&
                                                          u.IsEmailVerified &&
                                                          u.PasswordHash == null)
                                              .ExecuteUpdateAsync(setters  => setters.SetProperty(u => u.PasswordHash, passwordHash), cancellationToken);

        if(userUpdated != 1)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}