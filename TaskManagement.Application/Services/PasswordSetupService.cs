using System.Security.Cryptography;
using System.Text;
using Taskmanagement.Application.Interfaces;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Services;

// Help set up password for the first time
public class PasswordSetupService(IPasswordSetupRepository passwordSetupRepository, IPasswordService passwordService) : IPasswordSetupService
{
    private readonly IPasswordSetupRepository _passwordSetupRepository = passwordSetupRepository;
    private readonly IPasswordService _passwordService = passwordService; 
    public async Task CompletePasswordSetupAsync(CompletePasswordSetupRequestDto request, CancellationToken cancellationToken = default)
    {
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Token)));
        var passwordHash = _passwordService.HashPassword(request.Password);

        var completed = await _passwordSetupRepository.CompletePasswordSetupAsync(tokenHash, passwordHash, DateTime.UtcNow, cancellationToken);

        if (!completed)
        {
            throw new ArgumentException("The Password setup link is invalid expired or already been used");
        }
    }
}