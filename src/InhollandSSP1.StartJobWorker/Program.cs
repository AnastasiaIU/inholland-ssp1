using Azure.Data.Tables;
using Azure.Identity;
using Azure.Storage.Queues;
using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Infrastructure.Buienradar;
using InhollandSSP1.Infrastructure.Configuration;
using InhollandSSP1.Infrastructure.Storage;
using InhollandSSP1.StartJobWorker;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

// Configure the values used by the worker
builder.Services
    .AddOptions<AzureStorageOptions>()
    .Bind(builder.Configuration.GetSection(AzureStorageOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.AccountName),
        "Azure Storage account name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.StartQueueName),
        "Start queue name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ImageQueueName),
        "Image queue name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.StatusTableName),
        "Status table name is required.")
    .ValidateOnStart();

builder.Services
    .AddOptions<BuienradarOptions>()
    .Bind(builder.Configuration.GetSection(BuienradarOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.BaseUrl),
        "Buienradar base URL is required.")
    .ValidateOnStart();

// Azure authentication
builder.Services.AddSingleton(_ => new DefaultAzureCredential());

// Azure Queue Storage client
builder.Services.AddSingleton(serviceProvider =>
{
    var storageOptions = serviceProvider
        .GetRequiredService<IOptions<AzureStorageOptions>>()
        .Value;

    var credential = serviceProvider
        .GetRequiredService<DefaultAzureCredential>();

    var queueServiceUri = new Uri(
        $"https://{storageOptions.AccountName}.queue.core.windows.net");

    return new QueueServiceClient(
        queueServiceUri,
        credential,
        new QueueClientOptions
        {
            MessageEncoding = QueueMessageEncoding.Base64
        });
});

// Register the queue implementation
builder.Services.AddSingleton<IQueueService, QueueService>();

// Configure the HTTP client used to call Buienradar
builder.Services.AddHttpClient<IWeatherService, WeatherService>(
    (serviceProvider, httpClient) =>
    {
        var options = serviceProvider
            .GetRequiredService<IOptions<BuienradarOptions>>()
            .Value;
        
        httpClient.BaseAddress = new Uri(options.BaseUrl);
    });

// Register the background worker
builder.Services.AddHostedService<Worker>();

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

builder.Services.AddSingleton<
    IImageJobStatusService,
    ImageJobStatusService>();

var host = builder.Build();

await host.RunAsync();
