@description('Azure region where the job is deployed.')
param location string

@description('Name of the Container Apps Job.')
param jobName string

@description('Container Apps environment resource ID.')
param environmentId string

@description('Azure Container Registry name.')
param registryName string

@description('Azure Container Registry login server.')
param registryLoginServer string

@description('Full container image name, including its tag.')
param imageName string

@description('Azure Storage account name.')
param storageAccountName string

@description('Name of the image-processing queue.')
param imageQueueName string

@description('Name of the Blob container for generated images.')
param imageContainerName string

@description('Unsplash API base URL.')
param unsplashBaseUrl string = 'https://api.unsplash.com/'

@description('Unsplash photo ID.')
param unsplashPhotoId string

@secure()
@description('Unsplash API access key.')
param unsplashAccessKey string

@description('Tags applied to the Container Apps Job.')
param tags object = {}

@description('Name of the table containing image job progress.')
param statusTableName string

resource registry 'Microsoft.ContainerRegistry/registries@2025-11-01' existing = {
  name: registryName
}

resource storageAccount 'Microsoft.Storage/storageAccounts@2026-04-01' existing = {
  name: storageAccountName
}

var registryCredentials = registry.listCredentials()

resource imageWorker 'Microsoft.App/jobs@2026-01-01' = {
  name: jobName
  location: location
  tags: tags

  identity: {
    type: 'SystemAssigned'
  }

  properties: {
    environmentId: environmentId

    configuration: {
      triggerType: 'Event'
      replicaTimeout: 180
      replicaRetryLimit: 3

      registries: [
        {
          server: registryLoginServer
          username: registryCredentials.username
          passwordSecretRef: 'registry-password'
        }
      ]

      secrets: [
        {
          name: 'registry-password'
          value: registryCredentials.passwords[0].value
        }
        {
          name: 'unsplash-access-key'
          value: unsplashAccessKey
        }
      ]

      eventTriggerConfig: {
        parallelism: 1
        replicaCompletionCount: 1

        scale: {
          minExecutions: 0
          maxExecutions: 10
          pollingInterval: 10

          rules: [
            {
              name: 'image-queue'
              type: 'azure-queue'
              identity: 'system'

              metadata: {
                accountName: storageAccountName
                queueName: imageQueueName
                queueLength: '1'
              }

              auth: []
            }
          ]
        }
      }
    }

    template: {
      containers: [
        {
          name: 'image-worker'
          image: imageName

          env: [
            {
              name: 'DOTNET_ENVIRONMENT'
              value: 'Production'
            }
            {
              name: 'Unsplash__BaseUrl'
              value: unsplashBaseUrl
            }
            {
              name: 'Unsplash__PhotoId'
              value: unsplashPhotoId
            }
            {
              name: 'Unsplash__AccessKey'
              secretRef: 'unsplash-access-key'
            }
            {
              name: 'AzureStorage__AccountName'
              value: storageAccountName
            }
            {
              name: 'AzureStorage__ImageQueueName'
              value: imageQueueName
            }
            {
              name: 'AzureStorage__ImageContainerName'
              value: imageContainerName
            }
            {
              name: 'AzureStorage__StatusTableName'
              value: statusTableName
            }
          ]

          resources: {
            cpu: json('0.25')
            memory: '0.5Gi'
          }
        }
      ]
    }
  }
}

var storageQueueDataContributorRoleId = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions',
  '974c5e8b-45b9-4653-ba55-5f855dd0fb88'
)

var storageBlobDataContributorRoleId = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions',
  'ba92f5b4-2d11-453d-a403-e96b0029c9fe'
)

var storageTableDataContributorRoleId = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions',
  '0a9a7e1f-b9d0-4cc4-a60d-0319b160aaa3'
)

resource queueDataContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(
    storageAccount.id,
    imageWorker.id,
    storageQueueDataContributorRoleId
  )
  scope: storageAccount

  properties: {
    principalId: imageWorker.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: storageQueueDataContributorRoleId
  }
}

resource blobDataContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(
    storageAccount.id,
    imageWorker.id,
    storageBlobDataContributorRoleId
  )
  scope: storageAccount

  properties: {
    principalId: imageWorker.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: storageBlobDataContributorRoleId
  }
}

resource tableDataContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(
    storageAccount.id,
    imageWorker.id,
    storageTableDataContributorRoleId
  )
  scope: storageAccount

  properties: {
    principalId: imageWorker.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: storageTableDataContributorRoleId
  }
}

output jobName string = imageWorker.name
output principalId string = imageWorker.identity.principalId
