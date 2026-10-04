using './main.bicep'

param environmentName = 'dev'
param location = 'austriaeast'
param resourcePrefix = 'inhssp1'

param imageContainerName = 'weather-images'
param startQueueName = 'start-jobs'
param imageQueueName = 'image-jobs'

param unsplashAccessKey = readEnvironmentVariable('UNSPLASH_ACCESS_KEY', '')

param statusTableName = 'imagejobs'

param imageApiKey = readEnvironmentVariable('IMAGE_API_KEY', 'REPLACE_THIS_WITH_SECURE_API_KEY')
