using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TripleG3.YouVersion.Abstractions;
using TripleG3.YouVersion.Configuration;
using TripleG3.YouVersion.Constants;
using TripleG3.YouVersion.Models;
using TripleG3.YouVersion.Requests;

namespace TripleG3.YouVersion.Internal;

public sealed class YouVersionClient : IYouVersionClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly YouVersionOptions _options;

    public YouVersionClient(HttpClient httpClient, IOptions<YouVersionOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        if (!_httpClient.DefaultRequestHeaders.Accept.Any())
        {
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(YouVersionConstants.DefaultAcceptHeader));
        }
    }

    public Task<ApiResponsePage<BibleVersion>> GetVersionsAsync(GetVersionsRequest? request = null, CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(new Dictionary<string, string?>
        {
            ["fields"] = request?.Fields,
            ["page_size"] = request?.PageSize?.ToString(),
            ["next_page_token"] = request?.NextPageToken
        });

        return SendGetAsync<ApiResponsePage<BibleVersion>>($"versions{query}", null, cancellationToken);
    }

    public Task<VerseOfDayItem> GetVerseOfDayAsync(int dayOfYear, GetVerseOfDayRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dayOfYear);
        ArgumentNullException.ThrowIfNull(request);

        var query = BuildQuery(new Dictionary<string, string?>
        {
            ["fields"] = request.Fields,
            ["version_id"] = request.VersionId.ToString()
        });

        return SendGetAsync<VerseOfDayItem>($"verse_of_the_day/{dayOfYear}{query}", request.AcceptLanguage, cancellationToken);
    }

    public Task<ApiResponsePage<VerseOfDayItem>> GetVerseOfDayPageAsync(GetVerseOfDayPageRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var query = BuildQuery(new Dictionary<string, string?>
        {
            ["fields"] = request.Fields,
            ["page"] = request.Page?.ToString(),
            ["page_size"] = request.PageSize?.ToString(),
            ["version_id"] = request.VersionId.ToString()
        });

        return SendGetAsync<ApiResponsePage<VerseOfDayItem>>($"verse_of_the_day{query}", request.AcceptLanguage, cancellationToken);
    }

    public Task<ApiResponsePage<Bible>> GetBiblesAsync(GetBiblesRequest? request = null, CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(new Dictionary<string, string?>
        {
            ["language_ranges"] = request?.LanguageRanges,
            ["next_page_token"] = request?.NextPageToken,
            ["page_size"] = request?.PageSize?.ToString()
        });

        return SendGetAsync<ApiResponsePage<Bible>>($"bibles{query}", null, cancellationToken);
    }

    public Task<Bible> GetBibleAsync(string bibleId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bibleId);
        return SendGetAsync<Bible>($"bibles/{UrlEncoder.Default.Encode(bibleId)}", null, cancellationToken);
    }

    public Task<ApiResponsePage<BibleBook>> GetBibleBooksAsync(string bibleId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bibleId);
        return SendGetAsync<ApiResponsePage<BibleBook>>($"bibles/{UrlEncoder.Default.Encode(bibleId)}/books", null, cancellationToken);
    }

    public Task<BibleBook> GetBibleBookAsync(string bibleId, string bookUsfm, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookUsfm);
        return SendGetAsync<BibleBook>($"bibles/{UrlEncoder.Default.Encode(bibleId)}/books/{UrlEncoder.Default.Encode(bookUsfm)}", null, cancellationToken);
    }

    public Task<ApiResponsePage<BibleChapter>> GetBibleBookChaptersAsync(string bibleId, string bookUsfm, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookUsfm);
        return SendGetAsync<ApiResponsePage<BibleChapter>>($"bibles/{UrlEncoder.Default.Encode(bibleId)}/books/{UrlEncoder.Default.Encode(bookUsfm)}/chapters", null, cancellationToken);
    }

    public Task<ApiResponsePage<BibleVerse>> GetBibleBookChapterVersesAsync(string bibleId, string bookUsfm, int chapterNumber, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookUsfm);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(chapterNumber);

        return SendGetAsync<ApiResponsePage<BibleVerse>>($"bibles/{UrlEncoder.Default.Encode(bibleId)}/books/{UrlEncoder.Default.Encode(bookUsfm)}/chapters/{chapterNumber}/verses", null, cancellationToken);
    }

    public Task<ApiResponsePage<Highlight>> GetHighlightsAsync(GetHighlightsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.BibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.PassageId);

        var query = BuildQuery(new Dictionary<string, string?>
        {
            ["bible_id"] = request.BibleId,
            ["passage_id"] = request.PassageId,
            ["next_page_token"] = request.NextPageToken,
            ["page_size"] = request.PageSize?.ToString()
        });

        return SendGetAsync<ApiResponsePage<Highlight>>($"highlights{query}", null, cancellationToken);
    }

    private async Task<T> SendGetAsync<T>(string endpoint, string? acceptLanguage, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        request.Headers.Add(YouVersionConstants.DeveloperTokenHeader, _options.ApiKey);

        var languageToUse = acceptLanguage ?? _options.AcceptLanguage;
        if (!string.IsNullOrWhiteSpace(languageToUse))
        {
            request.Headers.AcceptLanguage.ParseAdd(languageToUse);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var model = JsonSerializer.Deserialize<T>(content, SerializerOptions);
        return model ?? throw new InvalidOperationException("YouVersion API response content was empty or invalid.");
    }

    private static string BuildQuery(IReadOnlyDictionary<string, string?> values)
    {
        var items = values
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}")
            .ToArray();

        return items.Length == 0 ? string.Empty : $"?{string.Join("&", items)}";
    }
}
