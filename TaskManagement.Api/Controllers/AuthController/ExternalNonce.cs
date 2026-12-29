using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Api.Controllers.AuthController;

public partial class AuthController : ControllerBase
{
    [HttpPost("google/nonce")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(ExternalNonceResponseDto),
        StatusCodes.Status200OK)]
    public ActionResult<ExternalNonceResponseDto> CreateGoogleNonce()
    {
        var result = _externalNonceService.Create("Google");

        SetExternalNonceCookie(
            result.BrowserBinding,
            result.ExpiresAtUtc
        );

        var response = new ExternalNonceResponseDto(
            result.Nonce,
            result.ExpiresAtUtc
        );

        return Ok(response);
    }
}