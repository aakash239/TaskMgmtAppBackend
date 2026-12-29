using TaskManagement.Core.Enums;

namespace TaskManagement.Application.DTOs;

public record ExternalLoginResultDto(
    ExternalLoginStatus Status,
    AuthSessionResultDto? Session = null
);