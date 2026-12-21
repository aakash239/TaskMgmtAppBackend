using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.DTOs;

public record VerifyEmailRequestDto
{
    [Required(ErrorMessage = "Verification Token is required.")]
    public string Token {get; init;} = string.Empty;
}