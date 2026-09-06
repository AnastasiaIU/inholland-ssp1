using InhollandSSP1.Configuration;
using InhollandSSP1.Services;

var builder = WebApplication.CreateBuilder(args);

// Load strongly-typed configuration from appsettings.json
builder.Services.Configure<BuienradarOptions>(
    builder.Configuration.GetSection("Buienradar"));

// Register API controllers
builder.Services.AddControllers();

// Register OpenAPI endpoint for development and testing
builder.Services.AddOpenApi();

// Register WeatherService and automatically provide HttpClient
builder.Services.AddHttpClient<IWeatherService, WeatherService>();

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
