using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.AuthController;

public partial class AuthController: ControllerBase
{
    // POST /api/auth/signup
    [HttpPost("signup")]
    [AllowAnonymous]                                            // no token needed to sign up
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
     [EnableRateLimiting("email")]
    public async Task<IActionResult> SignUp([FromBody] SignUpRequestDto request, CancellationToken cancellationToken)
    {
        await _emailVerificationService.RegisterAsync(request, cancellationToken);
        return Accepted(new
        {
            Message = "If registration was successful, a verification email has been successfully sent"
        });
    }
}
