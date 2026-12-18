namespace TaskManagement.Application.DTOs;

public record UserIdentityDto(
    int UserId,
    string Name,
    string Email,
    bool IsActive
);