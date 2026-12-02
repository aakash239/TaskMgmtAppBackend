using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.ProjectsController;

public partial class ProjectsController
{

   //POST /api/projects/3/members 
  [HttpPost("{projectId:int}/members")]
public async Task<IActionResult> AddMember(
    int projectId,
    [FromBody] AddProjectMemberRequestDto request,
    CancellationToken cancellationToken)
{
    await _projectService.AddMemberAsync(
        projectId,
        request,
        cancellationToken
    );

    return NoContent();
}
}