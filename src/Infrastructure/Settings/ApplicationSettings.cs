namespace Infrastructure.Settings;

public class ApplicationSettings
{
    public const string SectionName = "ApplicationSettings";

    public string UploadsPath { get; set; } = "uploads";

    public string[] AllowedOrigins { get; set; } = [];
}