using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.DTOs;

public record CompleteSignupRequestDto
{
    [Required(ErrorMessage = "Verification Token is Required.")]
    public string Token {get; set;} = string.Empty;


    [Required(ErrorMessage = "Password is Required.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Password length must be between 8 and 128 characters.")]
    public string Password {get; set;} = string.Empty;
}