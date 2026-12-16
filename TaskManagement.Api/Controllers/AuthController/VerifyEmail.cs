using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.AuthController;

public partial class AuthController: ControllerBase
{
    //POST /api/auth/verify-email
    [HttpPost("verify-email")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail([FromBody] CompleteSignupRequestDto request, CancellationToken cancellationToken)
    {
        await _emailVerificationService.CompleteSignupAsync(request, cancellationToken);
        return Ok(new
        {
            Message = "Email Verified Successfuly. You can now log in."
        });
    }
}