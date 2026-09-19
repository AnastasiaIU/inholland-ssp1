namespace InhollandSSP1.Api.Configuration;

public class AzureStorageOptions
{
    public const string SectionName = "AzureStorage";
    public string AccountName { get; set; } = string.Empty;
    public string ImageContainerName { get; set; } = string.Empty;
    public string StartQueueName { get; set; } = string.Empty;
    public string ImageQueueName { get; set; } = string.Empty;
}
