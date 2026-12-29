using System.Security.Cryptography;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Constants;

namespace TaskManagement.Infrastructure.Authentication;

public class ExternalNonceService : IExternalNonceService
{
    private sealed record NonceEntry(
        string Provider,
        string Nonce,
        DateTime ExpiresAtUtc
    );

    private readonly Dictionary<string, NonceEntry> _entries = new();

    private readonly object _lock = new();

    private const int MaximumActiveAttempts = 10000;

    public ExternalNonceDto Create(string provider)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);

        lock (_lock)
        {
            var now = DateTime.UtcNow;

            RemoveExpiredEntries(now);

            if (_entries.Count >= MaximumActiveAttempts)
            {
                throw new InvalidOperationException(
                    "External authentication capacity reached.");
            }

            var nonce = GenerateRandomValue(
                ExternalAuthConstants.NonceSizeInBytes);

            var browserBinding = GenerateRandomValue(
                ExternalAuthConstants.BrowserBindingSizeInBytes);

            var expiresAt = now.AddMinutes(
                ExternalAuthConstants.NonceLifetimeMinutes);

            _entries.Add(
                browserBinding,
                new NonceEntry(provider, nonce, expiresAt));

            return new ExternalNonceDto(
                nonce,
                browserBinding,
                expiresAt);
        }
    }

    public string? GetExpectedNonce(
        string provider,
        string browserBinding)
    {
        if (string.IsNullOrWhiteSpace(provider) ||
            string.IsNullOrWhiteSpace(browserBinding))
        {
            return null;
        }

        lock (_lock)
        {
            if (!_entries.TryGetValue(browserBinding, out var entry))
            {
                return null;
            }

            if (entry.ExpiresAtUtc <= DateTime.UtcNow)
            {
                _entries.Remove(browserBinding);
                return null;
            }

            if (!string.Equals(
                    entry.Provider,
                    provider,
                    StringComparison.Ordinal))
            {
                return null;
            }

            return entry.Nonce;
        }
    }

    public bool TryConsume(
        string provider,
        string browserBinding,
        string expectedNonce)
    {
        if (string.IsNullOrWhiteSpace(provider) ||
            string.IsNullOrWhiteSpace(browserBinding) ||
            string.IsNullOrWhiteSpace(expectedNonce))
        {
            return false;
        }

        lock (_lock)
        {
            if (!_entries.TryGetValue(browserBinding, out var entry))
            {
                return false;
            }

            if (entry.ExpiresAtUtc <= DateTime.UtcNow)
            {
                _entries.Remove(browserBinding);
                return false;
            }

            if (!string.Equals(
                    entry.Provider,
                    provider,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    entry.Nonce,
                    expectedNonce,
                    StringComparison.Ordinal))
            {
                return false;
            }

            return _entries.Remove(browserBinding);
        }
    }

    private static string GenerateRandomValue(int sizeInBytes)
    {
        var bytes = RandomNumberGenerator.GetBytes(sizeInBytes);

        return Convert.ToHexString(bytes);
    }

    private void RemoveExpiredEntries(DateTime now)
    {
        var expiredKeys = _entries
            .Where(entry => entry.Value.ExpiresAtUtc <= now)
            .Select(entry => entry.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _entries.Remove(key);
        }
    }
}