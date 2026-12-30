using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IUserRepository
{
    Task<UserCredentialsDto?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task UpdatePasswordHashAsync(int userId, string currentHash, string upgradedHash, CancellationToken cancellationToken = default);

    // Inserts a user and returns the saved user 
    Task<CreatedUserDto> CreateAsync(UserInsertDto user, CancellationToken cancellationToken = default);

    Task<ProjectMemberUserDto?> GetByNormalizedEmailForProjectAsync(string normalizedEmail,CancellationToken cancellationToken = default);

    Task<UserIdentityDto?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
    // Creates an unverified user without a password
    Task<CreatedUserDto> CreatePendingAsync(PendingUserInsertDto dto, CancellationToken cancellationToken = default);
    
    // Gets the user from the DB for Email verification using Normailzed Email 
    Task<EmailVerificationUserDto?> GetByEmailForVerificationAsync(string normalizedEmail, CancellationToken cancellationToken = default);
}
