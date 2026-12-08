namespace TaskManagement.Application.DTOs;

public record ProjectMemberUserDto(
    int UserId, // to create the project membership 
    string Name, // useful for the notification 
    string Email,// the notification recipient 
    bool IsActive // to ensure we do not add inactive accounts 
);