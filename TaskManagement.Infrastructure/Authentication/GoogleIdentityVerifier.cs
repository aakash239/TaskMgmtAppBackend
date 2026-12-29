using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Configuration;
using System.IdentityModel.Tokens.Jwt;

namespace TaskManagement.Infrastructure.Authentication;

public class GoogleIdentityVerifier(
    IOptions<GoogleSettings> googleOptions)
    : IExternalIdentityVerifier
{
    private readonly GoogleSettings _settings = googleOptions.Value;

    public string Provider => "Google";

    public async Task<ExternalIdentityDto?> VerifyAsync(
        string credential,
        string expectedNonce,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(credential) ||
            string.IsNullOrWhiteSpace(expectedNonce))
        {
            return null;
        }

        var validationSettings =
            new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _settings.ClientId }
            };

        try
        {
            var payload = await GoogleJsonWebSignature
                .ValidateAsync(credential, validationSettings)
                .WaitAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(payload.Subject))
            {
                return null;
            }

            var jwt = new JwtSecurityTokenHandler()
                .ReadJwtToken(credential);

            var nonce = jwt.Claims
                .FirstOrDefault(c => c.Type == "nonce")?.Value;

            if (!string.Equals(
                    nonce,
                    expectedNonce,
                    StringComparison.Ordinal))
            {
                return null;
            }

            return new ExternalIdentityDto(
                Provider,
                payload.Subject,
                payload.Email,
                payload.EmailVerified);
        }
        catch (InvalidJwtException)
        {
            return null;
        }
    }
}