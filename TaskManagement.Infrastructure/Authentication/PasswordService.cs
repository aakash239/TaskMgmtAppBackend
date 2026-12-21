using Microsoft.AspNetCore.Identity;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Infrastructure.Authentication;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<object> _passwordHasher = new();
    private static readonly object UserContext = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(UserContext, password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword, out string? upgradedHash)
    {
        var result = _passwordHasher.VerifyHashedPassword(UserContext, hashedPassword, providedPassword);
        upgradedHash = result == PasswordVerificationResult.SuccessRehashNeeded
            ? _passwordHasher.HashPassword(UserContext, providedPassword)
            : null;
        return result != PasswordVerificationResult.Failed;
    }
}
