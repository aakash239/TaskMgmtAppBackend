using System.ComponentModel.DataAnnotations;

namespace Taskmanagement.Application.DTOs;

public record ResendEmailVerificationRequestDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
    public string Email {get; set;} = string.Empty;
}