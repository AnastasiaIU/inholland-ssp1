@description('Azure region where the Storage resources are deployed.')
param location string

@description('Globally unique name of the Storage account.')
param storageAccountName string

@description('Name of the Blob container where generated images are stored.')
param imageContainerName string = 'weather-images'

@description('Name of the queue used to start image-generation processes.')
param startQueueName string = 'start-jobs'

@description('Name of the queue containing one image job per weather station.')
param imageQueueName string = 'image-jobs'

@description('Tags applied to the Storage account.')
param tags object = {}

resource storageAccount 'Microsoft.Storage/storageAccounts@2026-04-01' = {
  name: storageAccountName
  location: location
  tags: tags

  sku: {
    name: 'Standard_LRS'
  }

  kind: 'StorageV2'

  properties: {
    accessTier: 'Hot'
    supportsHttpsTrafficOnly: true
    minimumTlsVersion: 'TLS1_2'
    allowBlobPublicAccess: true
  }
}

resource blobService 'Microsoft.Storage/storageAccounts/blobServices@2026-04-01' = {
  name: 'default'
  parent: storageAccount
}

resource imageContainer 'Microsoft.Storage/storageAccounts/blobServices/containers@2026-04-01' = {
  name: imageContainerName
  parent: blobService

  properties: {
    publicAccess: 'Blob'
  }
}

resource queueService 'Microsoft.Storage/storageAccounts/queueServices@2026-04-01' = {
  name: 'default'
  parent: storageAccount
}

resource queues 'Microsoft.Storage/storageAccounts/queueServices/queues@2026-04-01' = [
  for queueName in [
    startQueueName
    imageQueueName
  ]: {
    name: queueName
    parent: queueService
  }
]

output storageAccountName string = storageAccount.name
output storageAccountId string = storageAccount.id
output imageContainerName string = imageContainer.name

output blobServiceUrl string = storageAccount.properties.primaryEndpoints.blob
output queueServiceUrl string = storageAccount.properties.primaryEndpoints.queue
