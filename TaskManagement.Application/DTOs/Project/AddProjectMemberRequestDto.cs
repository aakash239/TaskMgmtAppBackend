using System.ComponentModel.DataAnnotations;
namespace TaskManagement.Application.DTOs;
public record AddProjectMemberRequestDto(

[Required]
[EmailAddress]
string Email

);
