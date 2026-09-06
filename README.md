# Inholland Server Side Programming 1 - Weather Image Generator

Student project for Cloud Minor at Inholalnd Haarlem. ASP.NET Core and Azure application that generates weather-enhanced images from Buienradar data using queues, Blob Storage, and containerized services.

## Overview

This application exposes an HTTP API to request image generation with real-time weather data. It fetches weather information for 50 Dutch weather stations, retrieves public images, overlays weather data on them, and stores the results in Blob Storage, all processed asynchronously via queues.

## Features

- **Async Image Processing**: Queue-based architecture for fast API responses
- **Weather Integration**: Buienradar API for live Dutch weather station data
- **Batch Processing**: Fan-out pattern to process 50+ images in parallel
- **Cloud Storage**: Azure Blob Storage for image hosting
- **API Documentation**: HTTP request files for testing endpoints

## Tech Stack

- **Runtime**: .NET (ASP.NET Core)
- **Cloud Services**: Azure Container Apps / Azure Function Apps
- **Queues**: Azure Storage Queues
- **Storage**: Azure Blob Storage
- **Infrastructure**: Bicep templates
- **Image API**: Unsplash API
- **Weather API**: Buienradar API

## Getting Started

### Prerequisites
- .NET SDK
- Azure CLI
- PowerShell

### Local Development
1. Clone the repository
2. Configure `appsettings.json` with API keys and Azure credentials
3. Run: `dotnet run`
4. Test endpoints using `InhollandSSP1.http`

### Deployment
```powershell
./deploy.ps1
```
This script:
- Publishes the .NET application
- Creates Azure resources via Bicep template
- Deploys to Azure Container Apps/Function Apps

## API Endpoints

- `POST /api/images/generate` — Start image generation process
- `GET /api/images/{id}/status` — Check processing status
- `GET /api/images/{id}/results` — Fetch generated image links

See `InhollandSSP1.http` for detailed request examples.

## Project Structure

```
├── Program.cs                 # Application setup & DI
├── Services/                  # Business logic (WeatherService)
├── Controllers/               # API endpoints
├── Configuration/             # Options classes
├── Dtos/                      # Data transfer objects
├── deploy.ps1                 # Azure deployment script
├── infra/                     # Bicep templates
└── InhollandSSP1.http         # API documentation
```

## Attribution

This project uses weather data from [Buienradar.nl](https://www.buienradar.nl).

> (C)opyright Buienradar / RTL. Alle rechten voorbehouden.
>
> Deze feed mag vrij worden gebruikt onder voorwaarde van bronvermelding buienradar.nl inclusief een hyperlink naar https://www.buienradar.nl. Aan de feed kunnen door gebruikers of andere personen geen rechten worden ontleend.
