namespace TaskManagement.Application.DTOs;

public record PendingUserInsertDto(
    string Name,
    string Email,
    string NormalizedEmail
);