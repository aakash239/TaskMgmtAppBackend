using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.Infrastructure.Repositories;

public class UserExternalLoginRepository(AppDbContext context)
    : IUserExternalLoginRepository
{
    private readonly AppDbContext _context = context;

    public async Task<int?> GetUserIdByExternalLoginAsync(
        string provider,
        string providerUserId,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserExternalLogins
            .AsNoTracking()
            .Where(e => e.Provider == provider &&
                        e.ProviderUserId == providerUserId)
            .Select(e => (int?)e.UserId)      // returns null instead of zero 
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        int userId,
        string provider,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserExternalLogins
            .AnyAsync(e => e.UserId == userId &&
                           e.Provider == provider,
                      cancellationToken);
    }

    public async Task AddAsync(
        int userId,
        string provider,
        string providerUserId,
        CancellationToken cancellationToken = default)
    {
        var externalLogin = new UserExternalLogin
        {
            UserId = userId,
            Provider = provider,
            ProviderUserId = providerUserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserExternalLogins.Add(externalLogin);

        await _context.SaveChangesAsync(cancellationToken);
    }
}