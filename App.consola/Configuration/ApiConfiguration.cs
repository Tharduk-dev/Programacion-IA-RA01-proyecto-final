namespace App.consola.Configuration;

public class ApiConfiguration
{
    public const string SectionName = "Api";
    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; }
}