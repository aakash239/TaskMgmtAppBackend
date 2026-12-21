namespace Taskmanagement.Application.Interfaces;

public interface IPasswordSetupRepository
{
    Task<bool> CompletePasswordSetupAsync(string tokenHash, string passwordHash, DateTime currentTime, CancellationToken cancellationToken = default);
}