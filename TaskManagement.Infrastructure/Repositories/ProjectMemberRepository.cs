
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class ProjectMemberRepository(AppDbContext context) : IProjectMemberRepository
{
    private readonly AppDbContext _context = context;

    public async Task<bool> IsMemberAsync(int projectId, int userId, CancellationToken cancellationToken = default)
    {
        return await _context.ProjectMembers
                            .AnyAsync(
                                m => m.ProjectId == projectId &&
                                     m.UserId == userId,
                                cancellationToken
                            ); // to check if a matching record exists 
    }
}
