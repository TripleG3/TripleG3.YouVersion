using Microsoft.Extensions.Options;
using TripleG3.YouVersion.Configuration;
using TripleG3.YouVersion.Internal;
using TripleG3.YouVersion.Requests;
using TripleG3.YouVersion.Tests.TestDoubles;

namespace TripleG3.YouVersion.Tests;

public class YouVersionClientTests
{
    [Fact]
    public async Task GetVerseOfDayAsync_BuildsExpectedEndpointAndHeaders()
    {
        HttpRequestMessage? captured = null;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(request =>
            {
                captured = request;
                return FakeHttpMessageHandler.Json("""
                {
                  "day": 1,
                  "verse": { "human_reference": "Isaiah 43:19", "usfms": ["ISA.43.19"], "url": "https://example", "text": "text", "html": null },
                  "image": { "url": "https://image", "attribution": "© YouVersion" }
                }
                """);
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var result = await client.GetVerseOfDayAsync(1, new GetVerseOfDayRequest(1, AcceptLanguage: "es"));

        Assert.NotNull(captured);
        Assert.Equal("/1.0/verse_of_the_day/1?version_id=1", captured!.RequestUri!.PathAndQuery);
        Assert.True(captured.Headers.TryGetValues("X-YouVersion-Developer-Token", out var values));
        Assert.Contains("token", values!);
        Assert.Equal(1, result.Day);
    }

    [Fact]
    public async Task GetVersionsAsync_DeserializesListResponse()
    {
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(_ => FakeHttpMessageHandler.Json("""
            {
              "data": [
                { "id": 1, "title": "King James Version", "abbreviation": "KJV", "local_title": "King James Version", "local_abbreviation": "KJV", "copyright_short": "Crown Copyright in UK" }
              ],
              "next_page": false,
              "page_size": 25
            }
            """)),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var response = await client.GetVersionsAsync();

        Assert.Single(response.Data);
        Assert.Equal("KJV", response.Data[0].Abbreviation);
        Assert.False(response.NextPage);
    }

    [Fact]
    public async Task GetHighlightsAsync_UsesExpectedQueryString()
    {
        HttpRequestMessage? captured = null;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(request =>
            {
                captured = request;
                return FakeHttpMessageHandler.Json("{" + "\"data\":[],\"next_page\":false,\"page_size\":0}" );
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        await client.GetHighlightsAsync(new GetHighlightsRequest("1", "JHN.3.16", PageSize: 10));

        Assert.NotNull(captured);
        Assert.Equal("/1.0/highlights?bible_id=1&passage_id=JHN.3.16&page_size=10", captured!.RequestUri!.PathAndQuery);
    }
}
