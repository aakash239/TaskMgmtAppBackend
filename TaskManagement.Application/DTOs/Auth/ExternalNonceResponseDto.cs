namespace TaskManagement.Application.DTOs;

public record ExternalNonceResponseDto(
    string Nonce,
    DateTime ExpiresAtUtc
);