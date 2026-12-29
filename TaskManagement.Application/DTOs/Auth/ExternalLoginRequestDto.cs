using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.DTOs;

public class ExternalLoginRequestDto
{
    [Required]
    [MaxLength(16384)]
    public string Credential { get; set; } = string.Empty;

    [MaxLength(1024)]
    public string? Password { get; set; }
}