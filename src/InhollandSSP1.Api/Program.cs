using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using InhollandSSP1.Api.Configuration;
using InhollandSSP1.Api.Services;
using InhollandSSP1.Api.Services.Storage;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Load strongly-typed configuration from appsettings.json
builder.Services.Configure<BuienradarOptions>(
    builder.Configuration.GetSection("Buienradar"));
builder.Services.Configure<UnsplashOptions>(
    builder.Configuration.GetSection("Unsplash"));

// Register API controllers
builder.Services.AddControllers();

// Register OpenAPI endpoint for development and testing
builder.Services.AddOpenApi();

// Register WeatherService and ImageService and automatically provide
// HttpClient with the base URL from configuration
builder.Services.AddHttpClient<IWeatherService, WeatherService>(
    (serviceProvider, client) =>
    {
        var options = serviceProvider
        .GetRequiredService<IOptions<BuienradarOptions>>()
        .Value;

        client.BaseAddress = new Uri(options.BaseUrl);
    });
builder.Services.AddHttpClient<IImageService, ImageService>(
    (serviceProvider, client) =>
    {
        var options = serviceProvider
        .GetRequiredService<IOptions<UnsplashOptions>>()
        .Value;

        client.BaseAddress = new Uri(options.BaseUrl);
    });
builder.Services.AddScoped<IImageEditorService, ImageEditorService>();

// Register Azure Storage options and validate required fields
builder.Services
    .AddOptions<AzureStorageOptions>()
    .Bind(builder.Configuration.GetSection(AzureStorageOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.AccountName),
        "Azure Storage account name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ImageContainerName),
        "Azure Storage image container name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.StartQueueName),
        "Azure Storage start queue name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ImageQueueName),
        "Azure Storage image queue name is required.")
    .ValidateOnStart();

// Register Azure Credential
builder.Services.AddSingleton(_ => new DefaultAzureCredential());

// Register Azure Storage clients (BlobServiceClient and QueueServiceClient)
builder.Services.AddSingleton(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<AzureStorageOptions>>()
        .Value;

    var credential = serviceProvider
        .GetRequiredService<DefaultAzureCredential>();

    var serviceUri = new Uri(
        $"https://{options.AccountName}.blob.core.windows.net");

    return new BlobServiceClient(serviceUri, credential);
});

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

// Register BlobStorageService and QueueStorageService
builder.Services.AddSingleton<IBlobStorageService, BlobStorageService>();
builder.Services.AddSingleton<IQueueService, QueueService>();

var app = builder.Build();

// Enable OpenAPI only during local development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Apply authorization middleware
// (currently unused, but can be extended later)
app.UseAuthorization();

// Map controller endpoints (e.g. /api/weather)
app.MapControllers();

app.Run();
