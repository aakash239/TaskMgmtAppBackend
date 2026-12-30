using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace TaskManagement.Api.Controllers.AuthController;

[ApiController]
[Route("api/[controller]")]     // -> /api/auth
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public partial class AuthController : ControllerBase, IActionFilter
{
    private const string RefreshCookieName = "refreshToken";
    private const string ExternalNonceCookieName = "externalNonceBinding";
    private readonly IAuthService _authService;

    private readonly IExternalNonceService _externalNonceService;
    private readonly IWebHostEnvironment _environment;
    private readonly string[] _allowedOrigins;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IPasswordSetupService _passwordSetupService;

    public AuthController(
        IAuthService authService,
        IWebHostEnvironment environment,
        IConfiguration configuration,
        IExternalNonceService externalNonceService,
        IEmailVerificationService emailVerificationService,
        IPasswordSetupService passwordSetupService)
    {
        _authService = authService;
        _environment = environment;
        _externalNonceService = externalNonceService;
        _emailVerificationService = emailVerificationService;
        _passwordSetupService = passwordSetupService;
        
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        if (allowedOrigins == null)
        {
            if (environment.IsDevelopment())
            {
                allowedOrigins = ["http://localhost:4200"];
            }
            else
            {
                allowedOrigins = [];
            }
        }

        _allowedOrigins = allowedOrigins;
    }

    [NonAction]
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (HttpMethods.IsPost(Request.Method))
        {
            var csrfHeader = Request.Headers["X-CSRF"];
            bool validHeader = csrfHeader.Count == 1 && csrfHeader[0] == "1";
            bool validOrigin = true;

            // REST clients may omit Origin. Browsers must use our Angular origin.
            if (Request.Headers.TryGetValue("Origin", out var origin))
            {
                validOrigin = origin.Count == 1 && _allowedOrigins.Contains(origin[0]);
            }

            if (!validHeader || !validOrigin)
            {
                context.Result = Problem(statusCode: StatusCodes.Status403Forbidden,
                    title: "Forbidden", detail: "Send X-CSRF: 1 and use an allowed browser origin.");
                return;
            }
        }

    }

    [NonAction]
    public void OnActionExecuted(ActionExecutedContext context)
    {
    }

    private void SetRefreshTokenCookie(string token, DateTime expiresAt)
    {
        var options = GetRefreshCookieOptions();
        var utcExpiry = DateTime.SpecifyKind(expiresAt, DateTimeKind.Utc);
        options.Expires = new DateTimeOffset(utcExpiry);
        Response.Cookies.Append(RefreshCookieName, token, options);
    }

    private CookieOptions GetRefreshCookieOptions()
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/api/auth",
            IsEssential = true
        };

        bool isLocalhost = string.Equals(Request.Host.Host, "localhost", StringComparison.OrdinalIgnoreCase);
        if (_environment.IsDevelopment() && isLocalhost && !Request.IsHttps)
        {
            options.Secure = false;
        }

        return options;
    }
 private CookieOptions GetExternalNonceCookieOptions()
{
    var options = new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/api/auth/google",
        IsEssential = true
    };

    if (_environment.IsDevelopment()
        && Request.Host.Host == "localhost"
        && !Request.IsHttps)
    {
        options.Secure = false;
    }

    return options;
}

private void SetExternalNonceCookie(
    string browserBinding,
    DateTime expiresAt)
{
    var options = GetExternalNonceCookieOptions();

    options.Expires = new DateTimeOffset(
        DateTime.SpecifyKind(expiresAt, DateTimeKind.Utc)
    );

    Response.Cookies.Append(
        ExternalNonceCookieName,
        browserBinding,
        options
    );
}

private void DeleteExternalNonceCookie()
{
    Response.Cookies.Delete(
        ExternalNonceCookieName,
        GetExternalNonceCookieOptions()
    );
}

    // GET /api/auth/me
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new
        {
            UserId = User.FindFirstValue("sub"),   // read claims back out of the validated token
            Email = User.FindFirstValue("email"),
            Name = User.FindFirstValue("name")
        });
    }
}
