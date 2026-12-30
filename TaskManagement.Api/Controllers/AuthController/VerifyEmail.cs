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
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequestDto request, CancellationToken cancellationToken)
    {
        var setupToken = await _emailVerificationService.VerifyEmailAsync(request.Token, cancellationToken);
        return Ok(new
        {
            Message = "Email Verified Successfuly.",
            PasswordSetupToken = setupToken
        });
    }
}