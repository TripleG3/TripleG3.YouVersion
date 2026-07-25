using System.Net;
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
        var capturedRequests = new List<(string PathAndQuery, string? ApiKey, string? Accept)>();
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(request =>
            {
                request.Headers.TryGetValues("X-YVP-App-Key", out var apiKeyValues);
                capturedRequests.Add((
                    request.RequestUri!.PathAndQuery,
                    apiKeyValues?.SingleOrDefault(),
                    request.Headers.Accept.SingleOrDefault()?.MediaType));

                return capturedRequests.Count == 1
                    ? FakeHttpMessageHandler.Json("""{ "day": 1, "passage_id": "ISA.43.19" }""")
                    : FakeHttpMessageHandler.Json("""{ "id": "ISA.43.19", "content": "See,  I am doing a new thing!", "reference": "Isaiah 43:19" }""");
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var request = new GetVerseOfDayRequest(new DateOnly(2026, 1, 1), 206);
        var result = await client.GetVerseOfDayAsync(request);
        var cachedResult = await client.GetVerseOfDayAsync(request);

        Assert.Same(result, cachedResult);
        Assert.Equal(new DateOnly(2026, 1, 1), result.Date);
        Assert.Equal(206, result.BibleId);
        Assert.Equal("ISA.43.19", result.PassageId);
        Assert.Equal("Isaiah 43:19", result.Reference);
        Assert.Equal("See, I am doing a new thing!", result.Content);
        Assert.True(result.Available);
        Assert.Equal("© YouVersion 2026", result.Copyright);

        Assert.Collection(
            capturedRequests,
            request =>
            {
                Assert.Equal("/v1/verse_of_the_days/1", request.PathAndQuery);
                Assert.Equal("token", request.ApiKey);
                Assert.Equal("application/json", request.Accept);
            },
            request =>
            {
                Assert.Equal("/v1/bibles/206/passages/ISA.43.19?format=text&include_headings=false&include_notes=false", request.PathAndQuery);
                Assert.Equal("token", request.ApiKey);
                Assert.Equal("application/json", request.Accept);
            });
    }

    [Fact]
    public async Task GetVerseOfDayAsync_EncodesPassageIdAsUrlComponent()
    {
        var requestCount = 0;
        string? passagePath = null;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(request =>
            {
                requestCount++;
                if (requestCount == 1)
                {
                    return FakeHttpMessageHandler.Json("""{ "day": 2, "passage_id": "JHN.3.16/17" }""");
                }

                passagePath = request.RequestUri!.PathAndQuery;
                return FakeHttpMessageHandler.Json("""{ "id": "JHN.3.16/17", "content": "For God so loved", "reference": "John 3:16-17" }""");
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        await client.GetVerseOfDayAsync(new GetVerseOfDayRequest(new DateOnly(2026, 1, 2), 206));

        Assert.Equal(
            "/v1/bibles/206/passages/JHN.3.16%2F17?format=text&include_headings=false&include_notes=false",
            passagePath);
    }

    [Fact]
    public async Task GetVerseOfDayAsync_ReturnsUnavailableForNonSuccessResponse()
    {
        var requestCount = 0;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(_ =>
            {
                requestCount++;
                return FakeHttpMessageHandler.Json("{}", HttpStatusCode.Unauthorized);
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var request = new GetVerseOfDayRequest(new DateOnly(2026, 1, 3), 206);
        var result = await client.GetVerseOfDayAsync(request);
        var cachedResult = await client.GetVerseOfDayAsync(request);

        Assert.Same(result, cachedResult);
        Assert.Equal(1, requestCount);
        Assert.False(result.Available);
        Assert.Empty(result.PassageId);
        Assert.Equal("Unavailable", result.Content);
    }

    [Fact]
    public async Task GetVerseOfDayAsync_UsesReferenceWhenPassageContentIsMissing()
    {
        var requestCount = 0;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(_ =>
            {
                requestCount++;
                return requestCount == 1
                    ? FakeHttpMessageHandler.Json("""{ "day": 4, "passage_id": "PSA.23.1" }""")
                    : FakeHttpMessageHandler.Json("""{ "id": "PSA.23.1", "content": "  \n\t ", "reference": "Psalm 23:1" }""");
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var result = await client.GetVerseOfDayAsync(new GetVerseOfDayRequest(new DateOnly(2026, 1, 4), 206));

        Assert.False(result.Available);
        Assert.Equal("PSA.23.1", result.PassageId);
        Assert.Equal("Psalm 23:1", result.Reference);
        Assert.Equal("Psalm 23:1", result.Content);
    }

    [Fact]
    public async Task GetVerseOfDayAsync_UsesPassageIdWhenContentAndReferenceAreMissing()
    {
        var requestCount = 0;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(_ =>
            {
                requestCount++;
                return requestCount == 1
                    ? FakeHttpMessageHandler.Json("""{ "day": 5, "passage_id": "ROM.8.28" }""")
                    : FakeHttpMessageHandler.Json("""{ "id": "ROM.8.28", "content": " " }""");
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var result = await client.GetVerseOfDayAsync(new GetVerseOfDayRequest(new DateOnly(2026, 1, 5), 206));

        Assert.False(result.Available);
        Assert.Equal("ROM.8.28", result.Content);
    }

    [Fact]
    public async Task GetBiblesAsync_UsesRequiredLanguageRangesAndDeserializesNumericIds()
    {
        HttpRequestMessage? captured = null;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(request =>
            {
                captured = request;
                return FakeHttpMessageHandler.Json("""
            {
              "data": [
                { "id": 12, "title": "American Standard Version", "abbreviation": "ASV", "localized_title": "American Standard Version", "books": ["GEN"] }
              ],
              "next_page_token": "next-token",
              "total_size": 11
            }
            """);
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var response = await client.GetBiblesAsync(new GetBiblesRequest(["en", "es"], PageSize: 10));

        Assert.NotNull(captured);
        Assert.Equal("/v1/bibles?language_ranges%5B%5D=en&language_ranges%5B%5D=es&page_size=10", captured!.RequestUri!.PathAndQuery);
        Assert.Single(response.Data);
        Assert.Equal(12, response.Data[0].Id);
        Assert.Equal("ASV", response.Data[0].Abbreviation);
        Assert.Equal("next-token", response.NextPageToken);
        Assert.Equal(11, response.TotalSize);
    }

    [Fact]
    public async Task GetPassageTextAsync_UsesExpectedEndpointAndDeserializesResponse()
    {
        HttpRequestMessage? captured = null;
        var client = new YouVersionClient(
            FakeHttpMessageHandler.CreateClient(request =>
            {
                captured = request;
                return FakeHttpMessageHandler.Json("""{ "id": "JHN.3.16", "content": "For God so loved the world.", "reference": "John 3:16" }""");
            }),
            Options.Create(new YouVersionOptions { ApiKey = "token" }));

        var passage = await client.GetPassageTextAsync(206, "JHN.3.16/17");

        Assert.NotNull(captured);
        Assert.Equal("/v1/bibles/206/passages/JHN.3.16%2F17?format=text&include_headings=false&include_notes=false", captured!.RequestUri!.PathAndQuery);
        Assert.Equal("JHN.3.16", passage.Id);
        Assert.Equal("John 3:16", passage.Reference);
    }
}
