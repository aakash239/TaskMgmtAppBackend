using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.Infrastructure.Repositories;

public class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
{
    private readonly AppDbContext _context = context;

    public async Task<RefreshTokenLookupDto?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return await _context.RefreshTokens.AsNoTracking()
                        .Where(rt => rt.TokenHash == tokenHash)
                        .Select(rt => new RefreshTokenLookupDto(
                            rt.RefreshTokenId,
                            rt.SessionId,
                            rt.Session.UserId,
                            rt.Session.ExpiresAt,
                            rt.ExpiresAt,
                            rt.Session.RevokedAt,
                            rt.RevokedAt,
                            rt.ReplacedByTokenId,
                            rt.Session.User.IsActive,
                            rt.Session.User.Name,
                            rt.Session.User.Email
                        )).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task CreateSessionAsync(int userId, Guid sessionId, string tokenHash, DateTime expiresAt, int maxActiveSessions, CancellationToken cancellationToken = default)
    {
        if (maxActiveSessions < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxActiveSessions), maxActiveSessions,
                "At least one active session must be allowed.");
        }

        var now = DateTime.UtcNow;
        if (expiresAt <= now)
        {
            throw new ArgumentOutOfRangeException(nameof(expiresAt), "Session expiry must be in the future.");
        }

        var activeSessions = await _context.UserSessions
                                        .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now)
                                        .OrderBy(s => s.CreatedAt)
                                        .ThenBy(s => s.SessionId)
                                        .ToListAsync(cancellationToken);

        if (activeSessions.Count >= maxActiveSessions)
        {
            int sessionsToRevoke = activeSessions.Count - maxActiveSessions + 1;
            foreach (var session in activeSessions.Take(sessionsToRevoke))
            {
                session.RevokedAt = now;
            }
        }

        var userSession = new UserSession
        {
            SessionId = sessionId,
            UserId = userId,
            CreatedAt = now,
            ExpiresAt = expiresAt
        };

        var refreshToken = new RefreshToken
        {
            SessionId = sessionId,
            TokenHash = tokenHash,
            CreatedAt = now,
            ExpiresAt = expiresAt
        };

        _context.UserSessions.Add(userSession);
        _context.RefreshTokens.Add(refreshToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> RotateTokenAsync(long refreshTokenId, string newTokenHash, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        if (expiresAt <= now)
        {
            return false;
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        // Claim the old token with one conditional SQL update. Concurrent refreshes
        // serialize here; only the request that changes one row can continue.
        var claimed = await _context.RefreshTokens
            .Where(rt => rt.RefreshTokenId == refreshTokenId &&
                         rt.RevokedAt == null &&
                         rt.ReplacedByTokenId == null &&
                         rt.ExpiresAt > now &&
                         rt.Session.RevokedAt == null &&
                         rt.Session.ExpiresAt > now &&
                         rt.Session.User.IsActive)
            .ExecuteUpdateAsync(setters => setters.SetProperty(rt => rt.RevokedAt, now), cancellationToken);

        if (claimed != 1)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        var oldToken = await _context.RefreshTokens
            .AsNoTracking()
            .Where(rt => rt.RefreshTokenId == refreshTokenId)
            .Select(rt => new { rt.SessionId, rt.Session.ExpiresAt })
            .SingleAsync(cancellationToken);

        var newToken = new RefreshToken
        {
            SessionId = oldToken.SessionId,
            TokenHash = newTokenHash,
            CreatedAt = now,
            ExpiresAt = expiresAt > oldToken.ExpiresAt ? oldToken.ExpiresAt : expiresAt
        };

        _context.RefreshTokens.Add(newToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _context.RefreshTokens
            .Where(rt => rt.RefreshTokenId == refreshTokenId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(rt => rt.ReplacedByTokenId, newToken.RefreshTokenId), cancellationToken);
        await _context.UserSessions
            .Where(s => s.SessionId == oldToken.SessionId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.LastActivityAt, now), cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RevokeSessionsAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _context.UserSessions
                                    .FirstOrDefaultAsync(s => s.SessionId == sessionId, cancellationToken);

        if(session == null || session.RevokedAt != null)
        {
            return false;
        }

        session.RevokedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> RevokeAllSessionsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var activeSessions = await _context.UserSessions
                                        .Where(s => s.UserId == userId &&
                                        s.RevokedAt == null && s.ExpiresAt > now)
                                        .ToListAsync(cancellationToken);
        
        foreach(var session in activeSessions)
        {
            session.RevokedAt = now;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return activeSessions.Count;
    }
}
