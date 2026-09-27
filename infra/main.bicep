targetScope = 'resourceGroup'

@description('Deployment environment, for example dev or prod.')
@allowed([
  'dev'
  'prod'
])
param environmentName string = 'dev'

@description('Azure region where resources are deployed.')
param location string = resourceGroup().location

@description('Prefix used in Azure resource names.')
param resourcePrefix string = 'inhssp1'

@description('Name of the Blob container for generated images.')
param imageContainerName string = 'weather-images'

@description('Name of the process-start queue.')
param startQueueName string = 'start-jobs'

@description('Name of the image-processing queue.')
param imageQueueName string = 'image-jobs'

@description('Container image tag to deploy.')
param imageTag string = 'latest'

var commonTags = {
  application: 'InhollandSSP1'
  environment: environmentName
  managedBy: 'Bicep'
}

var uniqueSuffix = uniqueString(subscription().subscriptionId, resourceGroup().id)

var storageAccountName = take(
  toLower('st${resourcePrefix}${environmentName}${uniqueSuffix}'),
  24
)

var containerRegistryName = take(
  toLower('acr${resourcePrefix}${environmentName}${uniqueSuffix}'),
  50
)

var containerAppsEnvironmentName = 'cae-${resourcePrefix}-${environmentName}'

var logAnalyticsWorkspaceName = 'log-${resourcePrefix}-${environmentName}'

var apiContainerAppName = 'ca-${resourcePrefix}-api-${environmentName}'

var apiImage = '${containerRegistry.outputs.loginServer}/inh-ssp1-api:${imageTag}'

var startJobWorkerName = 'job-${resourcePrefix}-start-${environmentName}'

var startJobWorkerImage = '${containerRegistry.outputs.loginServer}/inh-ssp1-start-job-worker:${imageTag}'

module storage './modules/storage.bicep' = {
  name: 'storage-${environmentName}'

  params: {
    location: location
    storageAccountName: storageAccountName
    imageContainerName: imageContainerName
    startQueueName: startQueueName
    imageQueueName: imageQueueName
    tags: commonTags
  }
}

module containerRegistry './modules/containerRegistry.bicep' = {
  name: 'container-registry-${environmentName}'

  params: {
    registryName: containerRegistryName
    location: location
    tags: commonTags
  }
}

module containerAppsEnvironment './modules/containerAppsEnvironment.bicep' = {
  name: 'container-apps-environment-${environmentName}'

  params: {
    location: location
    environmentName: containerAppsEnvironmentName
    logAnalyticsWorkspaceName: logAnalyticsWorkspaceName
    tags: commonTags
  }
}

module apiContainerApp './modules/apiContainerApp.bicep' = {
  name: 'api-container-app-${environmentName}'

  params: {
    location: location
    appName: apiContainerAppName
    environmentId: containerAppsEnvironment.outputs.environmentId

    registryName: containerRegistry.outputs.name
    registryLoginServer: containerRegistry.outputs.loginServer
    imageName: apiImage

    storageAccountName: storage.outputs.storageAccountName
    startQueueName: startQueueName

    tags: commonTags
  }
}

module startJobWorker './modules/startJobWorker.bicep' = {
  name: 'start-job-worker-${environmentName}'

  params: {
    location: location
    jobName: startJobWorkerName

    environmentId: containerAppsEnvironment.outputs.environmentId

    registryName: containerRegistry.outputs.name

    registryLoginServer: containerRegistry.outputs.loginServer

    imageName: startJobWorkerImage

    storageAccountName: storage.outputs.storageAccountName

    startQueueName: startQueueName

    imageQueueName: imageQueueName

    tags: commonTags
  }
}

output storageAccountName string = storage.outputs.storageAccountName
output blobServiceUrl string = storage.outputs.blobServiceUrl
output queueServiceUrl string = storage.outputs.queueServiceUrl
output imageContainerName string = storage.outputs.imageContainerName
output containerRegistryName string = containerRegistry.outputs.name
output containerRegistryId string = containerRegistry.outputs.id
output containerRegistryLoginServer string = containerRegistry.outputs.loginServer
output containerAppsEnvironmentId string = containerAppsEnvironment.outputs.environmentId
output containerAppsEnvironmentName string = containerAppsEnvironment.outputs.environmentName
output logAnalyticsWorkspaceId string = containerAppsEnvironment.outputs.logAnalyticsWorkspaceId
output apiUrl string = apiContainerApp.outputs.appUrl
output startJobWorkerName string = startJobWorker.outputs.jobName
