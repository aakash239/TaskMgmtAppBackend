using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;
using TaskManagement.Core.Enums;

namespace TaskManagement.Api.Controllers.AuthController;

public partial class AuthController : ControllerBase
{
    [HttpPost("google/login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> GoogleLogin(
        [FromBody] ExternalLoginRequestDto request,
        CancellationToken cancellationToken)
    {
        // 1. Retrieve browser binding from the cookie.
        if (!Request.Cookies.TryGetValue(
                ExternalNonceCookieName,
                out var browserBinding)
            || string.IsNullOrWhiteSpace(browserBinding))
        {
            return ExternalLoginProblem(
                ExternalLoginStatus.InvalidNonce,
                StatusCodes.Status401Unauthorized,
                "The authentication attempt is missing or has expired.");
        }

        // 2. Execute external authentication.
        var result = await _authService.ExternalLoginAsync(
            "Google",
            request,
            browserBinding,
            cancellationToken);

        // 3. Clear the browser binding after successful authentication.
        if (result.Status == ExternalLoginStatus.Success
            && result.Session is not null)
        {
            DeleteExternalNonceCookie();

            SetRefreshTokenCookie(
                result.Session.RefreshToken,
                result.Session.RefreshTokenExpiresAtUtc);

            return Ok(result.Session.Response);
        }

        // 4. Map business outcomes to HTTP responses.
        return result.Status switch
        {
            ExternalLoginStatus.InvalidNonce =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status401Unauthorized,
                    "The authentication attempt is invalid or has expired."),

            ExternalLoginStatus.InvalidCredential =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status401Unauthorized,
                    "Google credential verification failed."),

            ExternalLoginStatus.AccountNotFound =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status404NotFound,
                    "Please register an account before signing in with Google."),

            ExternalLoginStatus.AccountInactive =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status403Forbidden,
                    "This account is inactive."),

            ExternalLoginStatus.PasswordRequired =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status409Conflict,
                    "Verify your account password to link your Google account."),

            ExternalLoginStatus.InvalidPassword =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status401Unauthorized,
                    "The provided password is incorrect."),

            ExternalLoginStatus.AccountLinkConflict =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status409Conflict,
                    "A conflicting external account link already exists."),

            ExternalLoginStatus.EmailNotVerified =>
                ExternalLoginProblem(
                    result.Status,
                    StatusCodes.Status403Forbidden,
                    "A verified email address is required."),

            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "External authentication failed.")
        };
    }

    private ObjectResult ExternalLoginProblem(
        ExternalLoginStatus status,
        int statusCode,
        string detail)
    {
        return Problem(
            statusCode: statusCode,
            title: "External authentication failed.",
            detail: detail,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = status.ToString()
            });
    }
}