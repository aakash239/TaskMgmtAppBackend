namespace TaskManagement.Application.DTOs;

public record EmailVerificationUserDto
(
    int UserId,
    string Name,
    string Email,
    bool IsActive,
    bool IsEmailVerified
);