using Azure.Data.Tables;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.ImageWorker;
using InhollandSSP1.Infrastructure.Configuration;
using InhollandSSP1.Infrastructure.ImageEditing;
using InhollandSSP1.Infrastructure.Storage;
using InhollandSSP1.Infrastructure.Unsplash;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

// Configuration required by this worker
builder.Services
    .AddOptions<AzureStorageOptions>()
    .Bind(builder.Configuration.GetSection(
        AzureStorageOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.AccountName),
        "Azure Storage account name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ImageQueueName),
        "Image queue name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ImageContainerName),
        "Image container name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.StatusTableName),
        "Status table name is required.")
    .ValidateOnStart();

builder.Services
    .AddOptions<UnsplashOptions>()
    .Bind(builder.Configuration.GetSection(
        UnsplashOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.BaseUrl),
        "Unsplash base URL is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.PhotoId),
        "Unsplash photo ID is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.AccessKey),
        "Unsplash access key is required.")
    .ValidateOnStart();

// Azure authentication
builder.Services.AddSingleton(_ => new DefaultAzureCredential());

// Azure Queue Storage client
builder.Services.AddSingleton(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<AzureStorageOptions>>()
        .Value;

    var credential = serviceProvider
        .GetRequiredService<DefaultAzureCredential>();

    var serviceUri = new Uri(
        $"https://{options.AccountName}.queue.core.windows.net");

    return new QueueServiceClient(
        serviceUri,
        credential,
        new QueueClientOptions
        {
            MessageEncoding = QueueMessageEncoding.Base64
        });
});

// Azure Blob Storage client
builder.Services.AddSingleton(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<AzureStorageOptions>>()
        .Value;

    var credential = serviceProvider
        .GetRequiredService<DefaultAzureCredential>();

    var serviceUri = new Uri(
        $"https://{options.AccountName}.blob.core.windows.net");

    return new BlobServiceClient(
        serviceUri,
        credential);
});

// Azure Table Storage client
builder.Services.AddSingleton(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<AzureStorageOptions>>()
        .Value;

    var credential = serviceProvider
        .GetRequiredService<DefaultAzureCredential>();

    var tableUri = new Uri(
        $"https://{options.AccountName}.table.core.windows.net");

    return new TableClient(
        tableUri,
        options.StatusTableName,
        credential);
});

// Unsplash HTTP client
builder.Services.AddHttpClient<IImageService, ImageService>(
    (serviceProvider, httpClient) =>
    {
        var options = serviceProvider
            .GetRequiredService<IOptions<UnsplashOptions>>()
            .Value;

        httpClient.BaseAddress = new Uri(options.BaseUrl);
    });

// Infrastructure service implementations
builder.Services.AddSingleton<IQueueService, QueueService>();
builder.Services.AddSingleton<IImageEditorService, ImageEditorService>();
builder.Services.AddSingleton<IBlobStorageService, BlobStorageService>();
builder.Services.AddSingleton<IImageJobStatusService,ImageJobStatusService>();

// Background worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

await host.RunAsync();
