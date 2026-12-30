namespace TaskManagement.Core.Configuration;

public class EmailSettings
{
    public const string SectionName = "Email";
    public string Host {get; set;} = string.Empty;
    public int Port {get; set;} = 587;
    public string Username {get; set;} = string.Empty;
    public string AppPassword {get; set;} = string.Empty;
    public string FromEmail {get; set;} = string.Empty;
    public string FromName {get; set;} = "Task Management";
    public string FrontendBaseUrl {get; set;} = string.Empty;
}