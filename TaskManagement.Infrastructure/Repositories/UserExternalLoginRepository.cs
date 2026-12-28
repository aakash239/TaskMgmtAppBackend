using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Entities;
using Microsoft.Data.SqlClient;
using TaskManagement.Core.Exceptions;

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

        _context.UserExternalLogins.Add(externalLogin); // ef core tracks the entity with state Added 

          try
        {
        await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        when (IsDuplicateExternalLogin(ex))  // catch block executes when both conditions true 
       {
        _context.Entry(externalLogin).State = EntityState.Detached; // Stop tracking this object. We no longer want to persist it.

        throw new ConflictException(
            "An external account link already exists.");
       }
    }

    private static bool IsDuplicateExternalLogin(
    DbUpdateException exception)
{
    var sqlException = exception.InnerException as SqlException;

    if (sqlException == null)
    {
        return false;
    }

    foreach (SqlError error in sqlException.Errors)
    {
        bool isUniqueConstraintError =
            error.Number == 2601 || error.Number == 2627; // 2601 - Duplicate key violation involving a unique index
            // 2627 - Violation of a primary key or unique constraint

        bool isExternalLoginConstraint =
            error.Message.Contains(
                "UQ_UserExternalLogins_Provider_ProviderUserId",
                StringComparison.Ordinal)
            ||
            error.Message.Contains(
                "UQ_UserExternalLogins_UserId_Provider",
                StringComparison.Ordinal);

        if (isUniqueConstraintError && isExternalLoginConstraint)
        {
            return true;
        }
    }

    return false;
}
}