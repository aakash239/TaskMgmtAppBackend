using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Taskmanagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.AuthController;

public partial class AuthController: ControllerBase
{
    // POSt /api/auth/resend-verification
    [HttpPost("resend-verification")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [EnableRateLimiting("email")]
    public async Task<IActionResult> ResendVerification([FromBody] ResendEmailVerificationRequestDto request, CancellationToken cancellationToken = default)
    {
        await _emailVerificationService.ResendVerificationAsync(request.Email, cancellationToken);
        return Accepted(new
        {
            Message = "If an unverifies account exists for this email, a verification email will be sent."
        });
    }
}