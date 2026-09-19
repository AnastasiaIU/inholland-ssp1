using './main.bicep'

param environmentName = 'dev'
param location = 'belgiumcentral'
param resourcePrefix = 'inhssp1'

param imageContainerName = 'weather-images'
param startQueueName = 'start-jobs'
param imageQueueName = 'image-jobs'
