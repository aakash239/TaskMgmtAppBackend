using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.DTOs;

public record CompletePasswordSetupRequestDto
{
    [Required(ErrorMessage = "Password setup token is required")]
    public string Token {get; init;} = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 128 characters")]
    public string Password {get; init;} = string.Empty;
}