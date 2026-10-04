using Azure;
using Azure.Data.Tables;

namespace InhollandSSP1.Infrastructure.Storage;

public class ImageResultEntity : ITableEntity
{
    public string PartitionKey { get; set; } = string.Empty;

    public string RowKey { get; set; } = string.Empty;

    public int StationId { get; set; }

    public string Result { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTimeOffset ProcessedAt { get; set; }

    public DateTimeOffset? Timestamp { get; set; }

    public ETag ETag { get; set; }
}
