using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IExternalIdentityVerifier
{
    string Provider { get; }

    Task<ExternalIdentityDto?> VerifyAsync(
        string credential,  //received from the external authentication provider.
        string expectedNonce, // unique, unpredictable value used to bind an authentication credential to a particular authentication attempt.
        CancellationToken cancellationToken = default);

        /*  backend
Generates a random nonce for the login attemptnonce = N123...
Angular
Supplies the nonce to Google Identity Services
Google
Returns a signed ID token containing the nonce
backend verifier
Validates the token and compares its nonce against the server's expected nonce*/
}