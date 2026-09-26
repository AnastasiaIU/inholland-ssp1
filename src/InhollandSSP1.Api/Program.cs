using Azure.Identity;
using Azure.Storage.Queues;
using InhollandSSP1.Api.Services;
using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Infrastructure.Configuration;
using InhollandSSP1.Infrastructure.Storage;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers
builder.Services.AddControllers();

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

// Application and infrastructure services
builder.Services.AddSingleton<IQueueService, QueueService>();

builder.Services.AddScoped<
    IImageGenerationService,
    ImageGenerationService>();

var app = builder.Build();

// Enable OpenAPI only during development
if (app.Environment.IsDevelopment()) app.MapOpenApi();

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Apply authorization middleware
// (currently unused, but can be extended later)
app.UseAuthorization();

// Map controller endpoints (e.g. /api/image-jobs)
app.MapControllers();

app.Run();
