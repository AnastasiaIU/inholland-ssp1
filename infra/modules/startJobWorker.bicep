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

@description('Name of the queue containing start-job messages.')
param startQueueName string

@description('Name of the queue receiving image-processing messages.')
param imageQueueName string

@description('Buienradar API base URL.')
param buienradarBaseUrl string = 'https://data.buienradar.nl/2.0/'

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

resource startJobWorker 'Microsoft.App/jobs@2026-01-01' = {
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
      ]

      eventTriggerConfig: {
        parallelism: 1
        replicaCompletionCount: 1

        scale: {
          minExecutions: 0
          maxExecutions: 1
          pollingInterval: 10

          rules: [
            {
              name: 'start-queue'
              type: 'azure-queue'
              identity: 'system'

              metadata: {
                accountName: storageAccountName
                queueName: startQueueName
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
          name: 'start-job-worker'
          image: imageName

          env: [
            {
              name: 'DOTNET_ENVIRONMENT'
              value: 'Production'
            }
            {
              name: 'Buienradar__BaseUrl'
              value: buienradarBaseUrl
            }
            {
              name: 'AzureStorage__AccountName'
              value: storageAccountName
            }
            {
              name: 'AzureStorage__StartQueueName'
              value: startQueueName
            }
            {
              name: 'AzureStorage__ImageQueueName'
              value: imageQueueName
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

var storageTableDataContributorRoleId = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions',
  '0a9a7e1f-b9d0-4cc4-a60d-0319b160aaa3'
)

resource queueDataContributorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(
    storageAccount.id,
    startJobWorker.id,
    'Storage Queue Data Contributor'
  )
  scope: storageAccount

  properties: {
    principalId: startJobWorker.identity.principalId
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
    startJobWorker.id,
    storageTableDataContributorRoleId
  )
  scope: storageAccount

  properties: {
    principalId: startJobWorker.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: storageTableDataContributorRoleId
  }
}

output jobName string = startJobWorker.name
output principalId string = startJobWorker.identity.principalId
