using FluentAssertions;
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
        // Arrange
        var queueService = new FakeQueueService();
        var statusService = new FakeImageJobStatusService();

        var options = Options.Create(new AzureStorageOptions
        {
            StartQueueName = "start-jobs"
        });

        var service = new ImageGenerationService(
            queueService,
            statusService,
            options);

        // Act
        var returnedJobId = await service.StartAsync();

        // Assert
        Assert.NotEqual(Guid.Empty, returnedJobId);
        Assert.Equal("start-jobs", queueService.SentQueueName);
        Assert.Equal(returnedJobId, statusService.CreatedJobId);

        var sentMessage = Assert.IsType<StartImageGenerationMessage>(
            queueService.SentMessage);

        Assert.Equal(returnedJobId, sentMessage.JobId);
        Assert.NotEqual(default, sentMessage.RequestedAt);
    }

    [Fact]
    public async Task StartAsync_WhenQueueSendFails_MarksJobAsFailed()
    {
        // Arrange
        var queueService = new FakeQueueService
        {
            SendException = new InvalidOperationException(
                "Queue unavailable.")
        };

        var statusService = new FakeImageJobStatusService();

        var options = Options.Create(
            new AzureStorageOptions
            {
                StartQueueName = "start-jobs"
            });

        var service = new ImageGenerationService(
            queueService,
            statusService,
            options);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.StartAsync());

        // Assert
        Assert.Equal("Queue unavailable.", exception.Message);

        Assert.NotNull(statusService.CreatedJobId);
        Assert.Equal(statusService.CreatedJobId, statusService.FailedJobId);
    }
}
