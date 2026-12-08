 
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;
namespace TaskManagement.Api.Controllers.TaskController;

public partial class TaskController{
//POST /api/projects/{projectId}/tasks/{taskId}/restore
[HttpPost("{taskId:int}/restore")]
[ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<TaskDto>> Restore(
    int projectId,
    int taskId,
    CancellationToken cancellationToken)
{
    var task = await _taskService.RestoreAsync(
        projectId,
        taskId,
        cancellationToken);

    return Ok(task);
} 

}