using InhollandSSP1.Api.Configuration;
using InhollandSSP1.Api.Services;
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
