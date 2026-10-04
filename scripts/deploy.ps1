[CmdletBinding()]
param(
    [string]$ResourceGroup = "rg-inhssp1-dev",
    [string]$Location = "austriaeast",
    [string]$Configuration = "Release",
    [string]$ImageTag = "",
    [switch]$SkipTests
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
if ($PSVersionTable.PSVersion.Major -ge 7) {
    $PSNativeCommandUseErrorActionPreference = $true
}

$repoRoot = Split-Path $PSScriptRoot -Parent
$solutionPath = Join-Path $repoRoot "InhollandSSP1.slnx"
$templatePath = Join-Path $repoRoot "infra/main.bicep"
$parameterPath = Join-Path $repoRoot "infra/main.dev.bicepparam"
$publishRoot = Join-Path $repoRoot "artifacts/publish"

function Assert-CommandExists([string]$Name) {
    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "Required command '$Name' is not installed or is not available on PATH."
    }
}

function Assert-EnvironmentVariable([string]$Name, [int]$MinimumLength = 1) {
    $value = [Environment]::GetEnvironmentVariable($Name)

    if ([string]::IsNullOrWhiteSpace($value) -or $value.Length -lt $MinimumLength) {
        throw "Environment variable '$Name' is missing or shorter than $MinimumLength characters."
    }

    if ($value -like "REPLACE_*") {
        throw "Environment variable '$Name' still contains a placeholder value."
    }
}

Write-Host "Checking deployment prerequisites..." -ForegroundColor Cyan
Assert-CommandExists "dotnet"
Assert-CommandExists "az"
Assert-CommandExists "git"
Assert-EnvironmentVariable "UNSPLASH_ACCESS_KEY"
Assert-EnvironmentVariable "IMAGE_API_KEY" 32

az account show --output none
if ($LASTEXITCODE -ne 0) {
    throw "Azure CLI is not authenticated. Run 'az login' and try again."
}

if ([string]::IsNullOrWhiteSpace($ImageTag)) {
    $ImageTag = (git -C $repoRoot rev-parse HEAD).Trim()
}

if ([string]::IsNullOrWhiteSpace($ImageTag)) {
    throw "Could not determine an image tag. Pass -ImageTag explicitly."
}

Write-Host "Using image tag: $ImageTag" -ForegroundColor Cyan

Write-Host "Restoring solution..." -ForegroundColor Cyan
dotnet restore $solutionPath

Write-Host "Building solution..." -ForegroundColor Cyan
dotnet build $solutionPath --configuration $Configuration --no-restore

if (-not $SkipTests) {
    Write-Host "Running tests..." -ForegroundColor Cyan
    dotnet test $solutionPath --configuration $Configuration --no-build
}

if (Test-Path $publishRoot) {
    Remove-Item $publishRoot -Recurse -Force
}

Write-Host "Publishing executable projects with dotnet CLI..." -ForegroundColor Cyan
dotnet publish (Join-Path $repoRoot "src/InhollandSSP1.Api/InhollandSSP1.Api.csproj") --configuration $Configuration --output (Join-Path $publishRoot "api") --no-restore
dotnet publish (Join-Path $repoRoot "src/InhollandSSP1.StartJobWorker/InhollandSSP1.StartJobWorker.csproj") --configuration $Configuration --output (Join-Path $publishRoot "start-job-worker") --no-restore
dotnet publish (Join-Path $repoRoot "src/InhollandSSP1.ImageWorker/InhollandSSP1.ImageWorker.csproj") --configuration $Configuration --output (Join-Path $publishRoot "image-worker") --no-restore

$resourceGroupExists = az group exists --name $ResourceGroup --output tsv
if ($resourceGroupExists -ne "true") {
    Write-Host "Creating resource group '$ResourceGroup'..." -ForegroundColor Cyan
    az group create --name $ResourceGroup --location $Location --output none
}

$bootstrapDeploymentName = "inhssp1-bootstrap-$([DateTime]::UtcNow.ToString('yyyyMMddHHmmss'))"

Write-Host "Deploying base Azure infrastructure..." -ForegroundColor Cyan

az deployment group create --name $bootstrapDeploymentName --resource-group $ResourceGroup --template-file $templatePath --parameters $parameterPath location=$Location imageTag=$ImageTag deployApplications=false --output none

$acrName = az deployment group show --name $bootstrapDeploymentName --resource-group $ResourceGroup --query "properties.outputs.containerRegistryName.value" --output tsv

if (:IsNullOrWhiteSpace($acrName)) {
    throw "The bootstrap deployment did not return a Container Registry name."
}

Write-Host "Container Registry ready: $acrName" -ForegroundColor Green

Push-Location $repoRoot
try {
    Write-Host "Building and pushing API image with ACR Tasks..." -ForegroundColor Cyan
    az acr build --registry $acrName --image "inh-ssp1-api:$ImageTag" --file "src/InhollandSSP1.Api/Dockerfile" .

    Write-Host "Building and pushing StartJobWorker image with ACR Tasks..." -ForegroundColor Cyan
    az acr build --registry $acrName --image "inh-ssp1-start-job-worker:$ImageTag" --file "src/InhollandSSP1.StartJobWorker/Dockerfile" .

    Write-Host "Building and pushing ImageWorker image with ACR Tasks..." -ForegroundColor Cyan
    az acr build --registry $acrName --image "inh-ssp1-image-worker:$ImageTag" --file "src/InhollandSSP1.ImageWorker/Dockerfile" .
}
finally {
    Pop-Location
}

$applicationDeploymentName = "inhssp1-dev-$($ImageTag.Substring(0, [Math]::Min(12, $ImageTag.Length)))"

Write-Host "Deploying Azure applications..." -ForegroundColor Cyan
az deployment group create --name $applicationDeploymentName --resource-group $ResourceGroup --template-file $templatePath --parameters $parameterPath location=$Location imageTag=$ImageTag deployApplications=true --output none

$apiUrl = az deployment group show --name $applicationDeploymentName --resource-group $ResourceGroup --query "properties.outputs.apiUrl.value" --output tsv

Write-Host "Deployment completed successfully." -ForegroundColor Green
Write-Host "API URL: $apiUrl"
