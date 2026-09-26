using System.Net;

namespace InhollandSSP1.Tests.TestDoubles;

public class FakeHttpMessageHandler(
    HttpResponseMessage response) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(response);
    }
}
