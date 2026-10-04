using Azure.Data.Tables;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using InhollandSSP1.Api.Authentication;
using InhollandSSP1.Api.Services;
using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Infrastructure.Configuration;
using InhollandSSP1.Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter());
        });

// Register OpenAPI endpoint for development and testing
builder.Services.AddOpenApi();

// Azure Storage configuration
builder.Services
    .AddOptions<AzureStorageOptions>()
    .Bind(builder.Configuration.GetSection(
        AzureStorageOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.AccountName),
        "Azure Storage account name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.StartQueueName),
        "Start queue name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.StatusTableName),
        "Status table name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ImageContainerName),
        "Image container name is required.")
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

    var queueServiceUri = new Uri(
        $"https://{options.AccountName}.queue.core.windows.net");

    return new QueueServiceClient(
        queueServiceUri,
        credential,
        new QueueClientOptions
    {
        MessageEncoding = QueueMessageEncoding.Base64
    });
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

// Application and infrastructure services
builder.Services.AddSingleton<IQueueService, QueueService>();

builder.Services.AddScoped<
    IImageGenerationService,
    ImageGenerationService>();

builder.Services.AddSingleton<
    IImageJobStatusService,
    ImageJobStatusService>();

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

builder.Services.AddSingleton<
    IBlobStorageService,
    BlobStorageService>();

builder.Services
    .AddOptions<ApiKeyOptions>()
    .Bind(builder.Configuration.GetSection(
        ApiKeyOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Key),
        "API key is required.")
    .ValidateOnStart();

builder.Services
    .AddAuthentication(
        ApiKeyAuthenticationHandler.SchemeName)
    .AddScheme<
        AuthenticationSchemeOptions,
        ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationHandler.SchemeName,
        _ => { });

builder.Services.AddAuthorization();

var app = builder.Build();

// Enable OpenAPI only during development
if (app.Environment.IsDevelopment()) app.MapOpenApi();

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Apply authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Map controller endpoints (e.g. /api/image-jobs)
app.MapControllers();

app.Run();
