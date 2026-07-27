namespace MDHExporter.Infrastructure.Api;

public class ApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;

    public string Ats { get; set; } = string.Empty;

    public string Language { get; set; } = "en";

    public int Limit { get; set; } = 400;
}