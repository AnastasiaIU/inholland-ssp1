using InhollandSSP1.Api.Services;
using InhollandSSP1.Application.Messages;
using InhollandSSP1.Infrastructure.Configuration;
using InhollandSSP1.Tests.TestDoubles;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Tests.Api.Services;

public class ImageGenerationServiceTests
{
    [Fact]
    public async Task StartAsync_SendsStartMessageAndReturnsJobId()
    {
        var queueService = new FakeQueueService();

        var options = Options.Create(new AzureStorageOptions
        {
            StartQueueName = "start-jobs"
        });

        var service = new ImageGenerationService(
            queueService,
            options);

        var returnedJobId = await service.StartAsync();

        Assert.NotEqual(Guid.Empty, returnedJobId);
        Assert.Equal("start-jobs", queueService.SentQueueName);

        var sentMessage = Assert.IsType<StartImageGenerationMessage>(
            queueService.SentMessage);

        Assert.Equal(returnedJobId, sentMessage.JobId);
        Assert.NotEqual(default, sentMessage.RequestedAt);
    }
}
