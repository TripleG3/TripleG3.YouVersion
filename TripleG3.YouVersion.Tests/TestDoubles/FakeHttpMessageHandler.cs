using System.Net;

namespace TripleG3.YouVersion.Tests.TestDoubles;

internal sealed class FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(handler(request));

    public static HttpClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> handler)
        => new(new FakeHttpMessageHandler(handler))
        {
            BaseAddress = new Uri("https://developers.youversionapi.com/1.0/")
        };

    public static HttpResponseMessage Json(string content, HttpStatusCode statusCode = HttpStatusCode.OK)
        => new(statusCode)
        {
            Content = new StringContent(content)
        };
}
