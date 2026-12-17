namespace TaskManagement.Application.Interfaces;

public interface IUserExternalLoginRepository
{
    Task<int?> GetUserIdByExternalLoginAsync(
        string provider,
        string providerUserId,
        CancellationToken cancellationToken = default); // returns user id if user exists and null if it does not 

    Task<bool> ExistsAsync(
        int userId,
        string provider,
        CancellationToken cancellationToken = default); // to check whether an existing user already has an account linked 
                                                        // to the provider 

    Task AddAsync(
        int userId,
        string provider,
        string providerUserId,
        CancellationToken cancellationToken = default); // add a new external account link after securely verifying acc. ownership
}