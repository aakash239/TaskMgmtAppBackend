namespace TaskManagement.Infrastructure.Entities;

public class EmailVerificationToken
{
    public int TokenId {get; set;}
    public int UserId {get; set;}
    public string TokenHash {get; set;} = string.Empty;
    public DateTime ExpiresAt {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public DateTime? UsedAt {get; set;}
    public DateTime? RevokedAt {get; set;}
}