 
 using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.ProjectsController;

public partial class ProjectsController
{
 
 
 
 // GET /api/projects/trash : deleted projects
// the current user belongs to, with their project role

    [HttpGet("trash")]
    public async Task<ActionResult<List<TrashedProjectDto>>> GetTrash(CancellationToken cancellationToken)
    => Ok(await _projectService.GetMyTrashAsync(cancellationToken));

}