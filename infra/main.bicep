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

@secure()
@description('Unsplash API access key.')
param unsplashAccessKey string

@description('Unsplash photo ID used as the source image.')
param unsplashPhotoId string = 'E9aetBe2w40'

@description('Name of the image-job status table.')
param statusTableName string = 'imagejobs'

@secure()
@minLength(32)
@description('API key required to start image-generation jobs.')
param imageApiKey string

@description('Whether the API and worker jobs should be deployed.')
param deployApplications bool = true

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

var imageWorkerName = 'job-${resourcePrefix}-image-${environmentName}'

var imageWorkerImage = '${containerRegistry.outputs.loginServer}/inh-ssp1-image-worker:${imageTag}'

module storage './modules/storage.bicep' = {
  name: 'storage-${environmentName}'

  params: {
    location: location
    storageAccountName: storageAccountName
    imageContainerName: imageContainerName
    startQueueName: startQueueName
    imageQueueName: imageQueueName
    tags: commonTags
    statusTableName: statusTableName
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

module apiContainerApp './modules/apiContainerApp.bicep' = if (deployApplications) {
  name: 'api-container-app-${environmentName}'

  params: {
    location: location
    appName: apiContainerAppName
    environmentId: containerAppsEnvironment.outputs.environmentId
    imageApiKey: imageApiKey

    registryName: containerRegistry.outputs.name
    registryLoginServer: containerRegistry.outputs.loginServer
    imageName: apiImage

    storageAccountName: storage.outputs.storageAccountName
    startQueueName: startQueueName
    statusTableName: statusTableName
    imageContainerName: imageContainerName

    tags: commonTags
  }
}

module startJobWorker './modules/startJobWorker.bicep' = if (deployApplications) {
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

    statusTableName: statusTableName

    tags: commonTags
  }
}

module imageWorker './modules/imageWorker.bicep' = if (deployApplications) {
  name: 'image-worker-${environmentName}'

  params: {
    location: location
    jobName: imageWorkerName

    environmentId: containerAppsEnvironment.outputs.environmentId

    registryName: containerRegistry.outputs.name

    registryLoginServer: containerRegistry.outputs.loginServer

    imageName: imageWorkerImage

    storageAccountName: storage.outputs.storageAccountName

    imageQueueName: imageQueueName

    imageContainerName: imageContainerName

    statusTableName: statusTableName

    unsplashPhotoId: unsplashPhotoId

    unsplashAccessKey: unsplashAccessKey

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
output apiUrl string = deployApplications ? apiContainerApp!.outputs.appUrl : ''
output startJobWorkerName string = deployApplications ? startJobWorker!.outputs.jobName : ''
output imageWorkerName string = deployApplications ? imageWorker!.outputs.jobName : ''
output statusTableName string = storage.outputs.statusTableName
