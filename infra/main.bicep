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

output storageAccountName string = storage.outputs.storageAccountName
output blobServiceUrl string = storage.outputs.blobServiceUrl
output queueServiceUrl string = storage.outputs.queueServiceUrl
output imageContainerName string = storage.outputs.imageContainerName
output containerRegistryName string = containerRegistry.outputs.name
output containerRegistryId string = containerRegistry.outputs.id
output containerRegistryLoginServer string = containerRegistry.outputs.loginServer
