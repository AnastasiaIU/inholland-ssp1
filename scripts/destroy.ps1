[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$ResourceGroup,

    [switch]$Force,

    [switch]$NoWait
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

if ($PSVersionTable.PSVersion.Major -ge 7) {
    $PSNativeCommandUseErrorActionPreference = $true
}

function Assert-CommandExists([string]$Name) {
    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "Required command '$Name' is not installed or is not available on PATH."
    }
}

Write-Host "Checking prerequisites..." -ForegroundColor Cyan
Assert-CommandExists "az"

az account show --output none
if ($LASTEXITCODE -ne 0) {
    throw "Azure CLI is not authenticated. Run 'az login' and try again."
}

$resourceGroupExists = az group exists --name $ResourceGroup --output tsv
if ($resourceGroupExists -ne "true") {
    Write-Host "Resource group '$ResourceGroup' does not exist. Nothing to delete." -ForegroundColor Yellow
    exit 0
}

$subscriptionName = az account show --query "name" --output tsv
$subscriptionId = az account show --query "id" --output tsv

Write-Host "The following deployment environment will be deleted:" -ForegroundColor Yellow
Write-Host "Subscription:   $subscriptionName ($subscriptionId)"
Write-Host "Resource group: $ResourceGroup"
Write-Host ""
Write-Host "Resources:" -ForegroundColor Yellow

az resource list --resource-group $ResourceGroup --query "[].{Name:name,Type:type,Location:location}" --output table

if (-not $Force) {
    Write-Host ""
    Write-Host "This permanently deletes the resource group and every resource and data inside it." -ForegroundColor Red
    $confirmation = Read-Host "Type the resource group name '$ResourceGroup' to continue"

    if ($confirmation -cne $ResourceGroup) {
        Write-Host "Deletion cancelled. The entered value did not exactly match the resource group name." -ForegroundColor Yellow
        exit 0
    }
}

Write-Host "Deleting resource group '$ResourceGroup'..." -ForegroundColor Cyan

if ($NoWait) {
    az group delete --name $ResourceGroup --yes --no-wait
    Write-Host "Deletion request accepted. Azure will delete the resource group in the background." -ForegroundColor Green
    exit 0
}

az group delete --name $ResourceGroup --yes

$stillExists = az group exists --name $ResourceGroup --output tsv
if ($stillExists -eq "true") {
    throw "Azure returned from the delete command, but resource group '$ResourceGroup' still exists."
}

Write-Host "Resource group '$ResourceGroup' and all contained resources were deleted successfully." -ForegroundColor Green
