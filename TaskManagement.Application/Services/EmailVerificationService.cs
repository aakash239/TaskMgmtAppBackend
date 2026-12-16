using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Taskmanagement.Application.Interfaces;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Configuration;

namespace TaskManagement.Application.Services;

public class EmailVerificationService(IUserRepository userRepository, IEmailVerificationRepository emailVerificationrepository, IEmailService emailService, IPasswordService passwordService, IOptions<EmailSettings> emailSettings) : IEmailVerificationService
{

    private readonly IUserRepository _userRepository = userRepository;
    private readonly IEmailVerificationRepository _emailVerificationrepository = emailVerificationrepository;
    private readonly IEmailService _emailService = emailService;
    private readonly IPasswordService _passwordService = passwordService;
    private readonly EmailSettings _emailSettings = emailSettings.Value;

    public async Task CompleteSignupAsync(CompleteSignupRequestDto request, CancellationToken cancellationToken = default)
    {
        var tokenHash = HashToken(request.Token);
        var currentTime = DateTime.UtcNow;
        
        var token = await _emailVerificationrepository.GetValidTokenByHashAsync(tokenHash, currentTime, cancellationToken) ?? throw new ArgumentException("The verification link is invalid or expired.");
        
        var passwordHash = _passwordService.HashPassword(request.Password);
        var completed = await _emailVerificationrepository.CompleteSignupAsync(token.TokenId, token.UserId, passwordHash, currentTime, cancellationToken);

        if (!completed)
        {
            throw new ArgumentException("The verification link is Invalid, Expired or already has been used.");
        }
    }

    public async Task RegisterAsync(SignUpRequestDto request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        var user = await _userRepository.CreatePendingAsync(new PendingUserInsertDto(
            request.Name.Trim(),
            email,
            normalizedEmail
        ), cancellationToken);

        await SendVerificationEmailAsync(user.UserId, request.Name.Trim(), email, cancellationToken);
    }

    public async Task ResendVerificationAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToUpperInvariant();
        var user = await _userRepository.GetByEmailForVerificationAsync(normalizedEmail, cancellationToken);

        // will not reveal if an email address has an account
        if(user is null || !user.IsActive || user.IsEmailVerified)
        {
            return;
        }

        await SendVerificationEmailAsync(user.UserId, user.Name, user.Email, cancellationToken);
    }

    private async Task SendVerificationEmailAsync(int userId, string name, string email, CancellationToken cancellationToken)
    {
        var currentTime = DateTime.UtcNow;

        // revoke previous links before creating a new one.
        await _emailVerificationrepository.RevokeActiveTokensAsync(userId, currentTime, cancellationToken);
        var rawToken = GenerateToken();
        var TokenHash = HashToken(rawToken);

        //verification link expires after 24 hours
        var expiresAt = currentTime.AddHours(24);
        await _emailVerificationrepository.AddAsync(userId, TokenHash, expiresAt, cancellationToken);

        var verificationUrl =
            $"{_emailSettings.FrontendBaseUrl.TrimEnd('/')}/verify-email?token={Uri.EscapeDataString(rawToken)}";


        var safeName = WebUtility.HtmlEncode(name);
        var safeUrl = WebUtility.HtmlEncode(verificationUrl);


        var htmlBody = $"""
            <h2>Verify your email address</h2>
            <p>Hello {safeName},</p>
            <p>Thank you for signing up for Task Management.</p>
            <p>Click the link below to verify your email address
            and set your password.</p>
            <p>
                <a href="{safeUrl}">Verify Email Address</a>
            </p>
            <p>This link expires in 24 hours.</p>
            <p>If you did not request this account, you can ignore this email.</p>
            """;

        await _emailService.SendEmailAsync(email, "Verify your Task Management Account", htmlBody, cancellationToken);
    }

    private static string HashToken(string rawToken)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(rawToken);
        var hashBytes = SHA256.HashData(tokenBytes);
        return Convert.ToHexString(hashBytes);
    }

    private static string GenerateToken()
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToHexString(tokenBytes);
    }

}