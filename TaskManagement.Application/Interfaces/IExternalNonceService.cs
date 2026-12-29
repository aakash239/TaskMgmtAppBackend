using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IExternalNonceService
{
    ExternalNonceDto Create(string provider);

    string? GetExpectedNonce(
        string provider,
        string browserBinding);

    bool TryConsume(
        string provider,
        string browserBinding,
        string expectedNonce);
}