namespace TaskManagement.Application.DTOs;


// used when we force user to set password (new login) using email verification
// used when an authenticated user resets their password 
public record PasswordSetupTokenDto(
    int TokenId,
    int UserId,
    string TokenHash,
    DateTime ExpiresAt,
    DateTime? UsedAt,
    DateTime? RevokedAt
);