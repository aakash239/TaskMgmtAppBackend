using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IEmailVerificationService
{
    // Create pending account and send verification email
    Task RegisterAsync(SignUpRequestDto request, CancellationToken cancellationToken = default);

    // Validate token, set password and verify account 
    Task CompleteSignupAsync(CompleteSignupRequestDto request, CancellationToken cancellationToken = default);

    // Generate and send replacement token
    Task ResendVerificationAsync(string email, CancellationToken cancellationToken = default);
}