namespace TaskManagement.Application.DTOs;

public record ExternalIdentityDto(
    string Provider,
    string ProviderUserId,
    string? Email,
    bool IsEmailVerified
);