using InhollandSSP1.Api.Configuration;
using InhollandSSP1.Api.Messages;
using InhollandSSP1.Api.Services.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController(IQueueService queueService) : Controller
{
    [HttpPost]
    public async Task<IActionResult> SendQueueMessage(
        IOptions<AzureStorageOptions> options,
        CancellationToken cancellationToken)
    {
        var message = new StartImageGenerationMessage(
            Guid.NewGuid(),
            DateTimeOffset.UtcNow);

        await queueService.SendAsync(
            options.Value.StartQueueName,
            message,
            cancellationToken);

        return Accepted(message);
    }

    [HttpPost("receive")]
    public async Task<IActionResult> ReceiveQueueMessage(
        IOptions<AzureStorageOptions> options,
        CancellationToken cancellationToken)
    {
        var received = await queueService
            .ReceiveAsync<StartImageGenerationMessage>(
                options.Value.StartQueueName,
                TimeSpan.FromMinutes(1),
                cancellationToken);

        if (received is null) return NoContent();

        await queueService.DeleteAsync(
            options.Value.StartQueueName,
            received,
            cancellationToken);

        return Ok(received);
    }
}
