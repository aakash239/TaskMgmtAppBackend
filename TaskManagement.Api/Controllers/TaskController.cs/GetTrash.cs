using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.TaskController;

public partial class TaskController
{
    [HttpGet("trash")]
    public async Task<ActionResult<List<TrashedTaskDto>>> GetTrash(
        int projectId,
        CancellationToken cancellationToken)
    {
        var tasks = await _taskService.GetMyTrashAsync(
            projectId,
            cancellationToken);

        return Ok(tasks);
    }
}