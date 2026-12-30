using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Taskmanagement.Application.Interfaces;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Services;
using TaskManagement.Core.Configuration;
using TaskManagement.Infrastructure.Authentication;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;

using TaskManagement.Infrastructure.Security;


namespace TaskManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Load and check the JWT settings before the API starts.
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .Validate(settings =>
                !string.IsNullOrWhiteSpace(settings.Issuer) &&
                !string.IsNullOrWhiteSpace(settings.Audience) &&
                !string.IsNullOrWhiteSpace(settings.Key) &&
                Encoding.UTF8.GetByteCount(settings.Key) >= 32 &&
                settings.AccessTokenExpiryMinutes == 15,
                "JWT issuer, audience, signing key, and 15-minute expiry must be configured.")
            .ValidateOnStart();

       services.AddOptions<GoogleSettings>()
      .Bind(configuration.GetSection(GoogleSettings.SectionName))
     .Validate( settings =>
        !string.IsNullOrWhiteSpace(settings.ClientId),
        "Google Client ID must be configured.")
     .Validate(
        settings => settings.ClientId.EndsWith(
            ".apps.googleusercontent.com",
            StringComparison.Ordinal),
        "Google Client ID must be a valid Google OAuth Client ID.")
    .ValidateOnStart();

        //Email configuration
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));

       

        services.AddScoped<IUserRepository, UserRepository>();         // one per request (depends on the scoped DbContext)
        services.AddScoped<IUserExternalLoginRepository, UserExternalLoginRepository>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectMemberRepository, ProjectMemberRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddScoped<IKanbanTemplateRepositiory, KanbanTemplateRepository>();
        services.AddScoped<IBoardRepository, BoardRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddSingleton<IExternalIdentityVerifier, GoogleIdentityVerifier>();
        services.AddSingleton<IExternalNonceService, ExternalNonceService>();
        services.AddScoped<IEmailVerificationRepository, EmailVerificationRepository>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IPasswordSetupRepository, PasswordSetupRepository>();


        var connectionString = configuration.GetConnectionString("defaultConnection");
        if (connectionString == null)
        {
            throw new InvalidOperationException("DB Connection string not configured properly");
        }


        // Services here
        // Database
        // Register EF Core's DbContext (scoped per request by default).
      
  

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        

        return services;
    }
}
