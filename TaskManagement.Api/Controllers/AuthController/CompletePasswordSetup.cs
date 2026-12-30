using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.AuthController;

public partial class AuthController: ControllerBase
{
    [HttpPost("complete-password-setup")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CompletePasswordSetup([FromBody] CompletePasswordSetupRequestDto request, CancellationToken cancellationToken = default)
    {
        await _passwordSetupService.CompletePasswordSetupAsync(request, cancellationToken);
        return Ok(new
        {
            Message = "Password setup completed successfully. You can now log in."
        });
    }
}