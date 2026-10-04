# Inholland SSP1: Azure Image Processing

Cloud-native image generation system built for the Azure + GitHub assignment. It starts an asynchronous job, retrieves current Buienradar weather data, generates one weather image per station, and stores the results in Azure Blob Storage.

## Implemented requirements

- Public `POST /api/image-jobs` endpoint protected with `X-API-Key`
- Unique job ID returned immediately
- Status and progress stored in Azure Table Storage
- Fan-out processing with separate start and image queues
- Buienradar weather data and Unsplash source images
- Generated images stored in private Azure Blob Storage
- Public API image links and temporary read-only SAS links
- Azure Container Apps API and event-driven worker jobs
- Complete infrastructure defined with Bicep
- Automated build, test, image publishing, and deployment with GitHub Actions
- PowerShell deployment and cleanup scripts

## Architecture

```text
POST /api/image-jobs
        |
        v
Azure Table Storage + start-jobs queue
        |
        v
StartJobWorker
        |
        v
image-jobs queue, one message per weather station
        |
        v
ImageWorker executions
        |
        +--> Azure Blob Storage
        +--> progress in Azure Table Storage
```

## Repository structure

```text
InhollandSSP1/
│
├── src/
│   ├── InhollandSSP1.Api/                 # Public HTTP API, API-key authentication and job status
│   ├── InhollandSSP1.StartJobWorker/      # Creates one image-processing message per weather station
│   ├── InhollandSSP1.ImageWorker/         # Generates images, uploads them, and updates job progress
│   ├── InhollandSSP1.Application/         # Shared interfaces, messages, models, and application contracts
│   └── InhollandSSP1.Infrastructure/      # Azure Storage, Buienradar, Unsplash, and image-editing implementations
│
├── tests/
│   └── InhollandSSP1.Tests/               # Unit tests for services, controllers, models, and workers
│
├── infra/
│   ├── main.bicep                         # Main Azure infrastructure definition
│   ├── main.dev.bicepparam                # Development-environment parameters
│   └── modules/                           # Bicep modules for Storage, ACR, Container Apps, and worker jobs
│
├── scripts/
│   ├── deploy.ps1                         # Builds, tests, publishes, provisions Azure, and deploys the application
│   └── destroy.ps1                        # Deletes a deployment resource group and all contained resources
│
├── docs/
│   └── api.http                           # Executable examples for testing all API endpoints
│
├── .github/
│   └── workflows/
│       ├── ci.yml                         # Restores, builds, and tests the solution
│       ├── build-images.yml               # Builds and pushes commit-tagged container images
│       └── deploy.yml                     # Deploys Bicep and the tested images to Azure
│
├── .env.example                           # Example local Docker configuration without real secrets
├── compose.yaml                           # Runs the API and workers locally with Docker Compose
├── InhollandSSP1.slnx                     # .NET solution
├── .gitignore                             # Excludes secrets and generated files
├── .dockerignore                          # Excludes unnecessary files from Docker build contexts
└── README.md                              # Project overview and usage instructions
```

## API

Full executable examples are available in [`docs/api.http`](docs/api.http).

Main endpoints:

```http
POST /api/image-jobs
X-API-Key: <provided separately>

GET /api/image-jobs/{jobId}
X-API-Key: <provided separately>

GET /api/image-jobs/{jobId}/images
GET /api/image-jobs/{jobId}/images/{imageName}

GET /api/image-jobs/{jobId}/blob-images
X-API-Key: <provided separately>
```

`/images` returns links through the API. `/blob-images` returns temporary read-only SAS links. The API key is provided separately and is not stored in Git.

## Local build and tests

Requirements: .NET 10 SDK, Azure CLI, and PowerShell 7.

```powershell
dotnet restore .\InhollandSSP1.slnx
dotnet build .\InhollandSSP1.slnx --configuration Release --no-restore
dotnet test .\InhollandSSP1.slnx --configuration Release --no-build
```

## Deploy everything

Set the required secrets in the current PowerShell session:

```powershell
$env:UNSPLASH_ACCESS_KEY = "<unsplash-access-key>"
$env:IMAGE_API_KEY = "<api-key-with-at-least-32-characters>"
```

Sign in and deploy:

```powershell
az login
.\scripts\deploy.ps1 -ResourceGroup "<resource-group>" -Location "<location>"
```

The script restores, builds, tests, and publishes the .NET projects, creates the resource group and base Azure resources, builds and pushes all container images, and deploys the API and worker jobs through Bicep.

## Remove an environment

This permanently deletes the resource group and all data inside it:

```powershell
.\scripts\destroy.ps1 -ResourceGroup "<resource-group>"
```

## GitHub Actions

- `ci.yml`: restores, builds, and tests pull requests and pushes to `main`
- `build-images.yml`: after successful CI, builds and pushes all three images with the commit SHA and `latest` tags
- `deploy.yml`: after successful image publishing, deploys Bicep and the exact commit-tagged images to Azure

Required GitHub configuration:

- Variables: `ACR_LOGIN_SERVER`, `AZURE_RESOURCE_GROUP`
- Secrets: `ACR_USERNAME`, `ACR_PASSWORD`, `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `UNSPLASH_ACCESS_KEY`, `IMAGE_API_KEY`

## Attribution

This project uses weather data from [Buienradar.nl](https://www.buienradar.nl).

> (C)opyright Buienradar / RTL. Alle rechten voorbehouden.
>
> Deze feed mag vrij worden gebruikt onder voorwaarde van bronvermelding buienradar.nl inclusief een hyperlink naar https://www.buienradar.nl. Aan de feed kunnen door gebruikers of andere personen geen rechten worden ontleend.

The source photograph used for image generation is provided by Unsplash: [Photo](https://unsplash.com/photos/cloudy-sky-during-daytime-E9aetBe2w40) by [Sam Schooler](https://unsplash.com/@sam) on [Unsplash](https://unsplash.com/).
