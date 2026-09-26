using System.Text.Json.Serialization;

namespace InhollandSSP1.Infrastructure.Unsplash.Dtos;

public class UnsplashResponse
{
    [JsonPropertyName("urls")]
    public UnsplashUrls Urls { get; set; } = new();
}

public class UnsplashUrls
{
    [JsonPropertyName("regular")]
    public string Regular { get; set; } = string.Empty;
}
