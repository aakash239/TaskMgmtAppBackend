namespace TaskManagement.Application.Interfaces;

public interface IProjectMemberRepository
{

   Task<bool> IsMemberAsync(int projectId, int userId, CancellationToken cancellationToken = default); 
 

}