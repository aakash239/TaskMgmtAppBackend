using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.Api.Controllers.BoardsController;

public partial class BoardsController
{
    // POST: api/boards
    // gets a user's board for a project and creates one if it doesn't exist
    [HttpGet("~/api/projects/{ProjectId:int}/boards/me")]
    public async Task<IActionResult> Create(int ProjectId, CancellationToken cancellationToken)
    {
        var board = await _boardService.GetOrCreateMyBoardAsync(ProjectId, UserId, cancellationToken);
        return Ok(board);
    }
}