using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IEmailVerificationService
{
    // Create pending account and send verification email
    Task RegisterAsync(SignUpRequestDto request, CancellationToken cancellationToken = default);

    // Generate and send replacement token
    Task ResendVerificationAsync(string email, CancellationToken cancellationToken = default);

    // Verify the email token
    Task<string> VerifyEmailAsync(string token, CancellationToken cancellationToken = default);
}