namespace TaskManagement.Core.Configuration;

public class GoogleSettings
{
    public const string SectionName = "ExternalAuthentication:Google";

    public string ClientId { get; set; } = string.Empty;
}