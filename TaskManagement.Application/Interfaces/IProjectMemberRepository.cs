using TaskManagement.Core.Enums;

namespace TaskManagement.Application.Interfaces;

public interface IProjectMemberRepository
{

   Task<bool> IsMemberAsync(int projectId, int userId, CancellationToken cancellationToken = default); 
   Task AddMemberAsync(int projectId, int userId, ProjectRole role, CancellationToken cancellationToken = default);
 

}