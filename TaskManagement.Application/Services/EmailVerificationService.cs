using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Taskmanagement.Application.Interfaces;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Configuration;
using TaskManagement.Core.Exceptions;

namespace TaskManagement.Application.Services;

public class EmailVerificationService(IUserRepository userRepository, IEmailVerificationRepository emailVerificationrepository, IEmailService emailService, IPasswordService passwordService, IOptions<EmailSettings> emailSettings) : IEmailVerificationService
{

    private readonly IUserRepository _userRepository = userRepository;
    private readonly IEmailVerificationRepository _emailVerificationrepository = emailVerificationrepository;
    private readonly IEmailService _emailService = emailService;
    private readonly IPasswordService _passwordService = passwordService;
    private readonly EmailSettings _emailSettings = emailSettings.Value;

    public async Task RegisterAsync(SignUpRequestDto request, CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        CreatedUserDto user;
        try
        {
            user = await _userRepository.CreatePendingAsync(
                new PendingUserInsertDto(name, email, normalizedEmail), cancellationToken);
        }
        catch (ConflictException)
        {
            await NotifyExistingAccountAsync(normalizedEmail, cancellationToken);
            return;
        }

        await SendVerificationEmailAsync(user.UserId, name, email, cancellationToken);
    }

    private async Task NotifyExistingAccountAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailForVerificationAsync(normalizedEmail, cancellationToken);
        if (user is null || !user.IsActive) return;

        if (!user.HasPassword)
        {
            await SendVerificationEmailAsync(user.UserId, user.Name, user.Email, cancellationToken);
            return;
        }

        var loginUrl = WebUtility.HtmlEncode($"{_emailSettings.FrontendBaseUrl.TrimEnd('/')}/login");
        await _emailService.SendEmailAsync(user.Email, "You already have an account",
            $"<p>Someone tried to sign up with this email. You can <a href=\"{loginUrl}\">log in</a>. If it wasn't you, ignore this message.</p>",
            cancellationToken);
    }

    public async Task ResendVerificationAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToUpperInvariant();
        var user = await _userRepository.GetByEmailForVerificationAsync(normalizedEmail, cancellationToken);

        // will not reveal if an email address has an account
        if(user is null || !user.IsActive || user.HasPassword)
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

    public async Task<string> VerifyEmailAsync(string token, CancellationToken cancellationToken = default)
    {
        var tokenHash = HashToken(token);
        var currentTime = DateTime.UtcNow;
        var verificationToken = await _emailVerificationrepository.GetValidTokenByHashAsync(tokenHash, currentTime, cancellationToken);

        if(verificationToken is null)
            throw new ArgumentException("The verification link is invalid or has expired");
        
        var rawSetupToken = GenerateToken();
        var setupTokenHash = HashToken(rawSetupToken);
        var setupTokenExpiry = currentTime.AddMinutes(15);

        var completed = await _emailVerificationrepository.CompleteEmailVerificationAsync(
                                                                verificationToken.TokenId,
                                                                verificationToken.UserId,
                                                                setupTokenHash,
                                                                currentTime,
                                                                setupTokenExpiry,
                                                                cancellationToken);

        if(!completed)
            throw new ArgumentException("The verification link is invalid or has expired");
        
        return rawSetupToken;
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