
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Core.Enums;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Entities;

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

   public async Task AddMemberAsync(int projectId, int userId, ProjectRole role, CancellationToken cancellationToken = default)
{
    var projectMember = new ProjectMember
    {
        ProjectId = projectId,
        UserId = userId,
        Role = role
    };

    await _context.ProjectMembers.AddAsync(
        projectMember,
        cancellationToken
    );

    await _context.SaveChangesAsync(cancellationToken);
}



}
