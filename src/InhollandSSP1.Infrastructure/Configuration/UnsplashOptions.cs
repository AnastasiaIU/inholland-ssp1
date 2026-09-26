namespace InhollandSSP1.Infrastructure.Configuration;

public class UnsplashOptions
{
    public const string SectionName = "Unsplash";
    public string BaseUrl { get; set; } = string.Empty;
    public string PhotoId { get; set; } = string.Empty;
    public string AccessKey { get; set; } = string.Empty;
}
