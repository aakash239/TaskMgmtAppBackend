using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface IPasswordSetupService
{
    Task CompletePasswordSetupAsync(CompletePasswordSetupRequestDto request, CancellationToken cancellationToken = default);
}