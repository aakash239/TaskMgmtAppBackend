namespace TaskManagement.Application.DTOs;

public record ExternalNonceDto(
    string Nonce,
    string BrowserBinding,
    DateTime ExpiresAtUtc
);