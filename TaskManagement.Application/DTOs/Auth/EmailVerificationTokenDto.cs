namespace TaskManagement.Application.DTOs;

public record EmailVerificationTokenDto(
    int TokenId,
    int UserId,
    string TokenHash,
    DateTime ExpiresAt,
    DateTime CreatedAt,
    DateTime? UsedAt,
    DateTime? RevokedAt
);