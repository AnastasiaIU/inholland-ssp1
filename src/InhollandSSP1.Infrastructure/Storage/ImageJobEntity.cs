using Azure;
using Azure.Data.Tables;

namespace InhollandSSP1.Infrastructure.Storage;

public class ImageJobEntity : ITableEntity
{
    public string PartitionKey { get; set; } = string.Empty;
    public string RowKey { get; set; } = "job";
    public string Status { get; set; } = string.Empty;
    public int TotalImages { get; set; }
    public int CompletedImages { get; set; }
    public int FailedImages { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
}
