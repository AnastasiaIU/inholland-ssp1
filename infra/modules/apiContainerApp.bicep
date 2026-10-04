@description('Azure region where the Container App is deployed.')
param location string

@description('Name of the API Container App.')
param appName string

@description('Container Apps environment resource ID.')
param environmentId string

@description('Azure Container Registry name.')
param registryName string

@description('Azure Container Registry login server.')
param registryLoginServer string

@description('Full API container image name.')
param imageName string

@description('Azure Storage account name.')
param storageAccountName string

@description('Name of the queue used to start jobs.')
param startQueueName string

@description('Tags applied to the Container App.')
param tags object = {}

@description('Name of the table containing image job progress.')
param statusTableName string

@description('Name of the Blob container containing generated images.')
param imageContainerName string

@secure()
@description('API key required to start image-generation jobs.')
param imageApiKey string

resource registry 'Microsoft.ContainerRegistry/registries@2025-11-01' existing = {
  name: registryName
}

resource storageAccount 'Microsoft.Storage/storageAccounts@2026-04-01' existing = {
  name: storageAccountName
}

var registryCredentials = registry.listCredentials()

resource api 'Microsoft.App/containerApps@2026-01-01' = {
  name: appName
  location: location
  tags: tags

  identity: {
    type: 'SystemAssigned'
  }

  properties: {
    environmentId: environmentId

    configuration: {
      activeRevisionsMode: 'Single'

      ingress: {
        external: true
        allowInsecure: false
        targetPort: 8080
        transport: 'auto'

        traffic: [
          {
            latestRevision: true
            weight: 100
          }
        ]
      }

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
          name: 'image-api-key'
          value: imageApiKey
}
      ]
    }

    template: {
      containers: [
        {
          name: 'api'
          image: imageName

          env: [
            {
              name: 'AzureStorage__AccountName'
              value: storageAccountName
            }
            {
              name: 'AzureStorage__StartQueueName'
              value: startQueueName
            }
            {
              name: 'AzureStorage__StatusTableName'
              value: statusTableName
            }
            {
              name: 'AzureStorage__ImageContainerName'
              value: imageContainerName
            }
            {
              name: 'ApiKey__Key'
              secretRef: 'image-api-key'
            }
          ]

          resources: {
            cpu: json('0.25')
            memory: '0.5Gi'
          }
        }
      ]

      scale: {
        minReplicas: 0
        maxReplicas: 2
      }
    }
  }
}

var storageTableDataContributorRoleId = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions',
  '0a9a7e1f-b9d0-4cc4-a60d-0319b160aaa3'
)

var storageBlobDataContributorRoleId = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions',
  'ba92f5b4-2d11-453d-a403-e96b0029c9fe'
)

resource queueDataContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(
    storageAccount.id,
    api.id,
    'Storage Queue Data Contributor'
  )
  scope: storageAccount

  properties: {
    principalId: api.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId(
      'Microsoft.Authorization/roleDefinitions',
      '974c5e8b-45b9-4653-ba55-5f855dd0fb88'
    )
  }
}

resource tableDataContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(
    storageAccount.id,
    api.id,
    storageTableDataContributorRoleId
  )
  scope: storageAccount

  properties: {
    principalId: api.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: storageTableDataContributorRoleId
  }
}

resource blobDataReaderRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(
    storageAccount.id,
    api.id,
    storageBlobDataContributorRoleId
  )
  scope: storageAccount

  properties: {
    principalId: api.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: storageBlobDataContributorRoleId
  }
}

output appName string = api.name
output appUrl string = 'https://${api.properties.configuration.ingress.fqdn}'
output principalId string = api.identity.principalId
