using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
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
    private readonly IMemoryCache _cache;
    private readonly ILogger<YouVersionClient> _logger;
    private readonly YouVersionOptions _options;

    public YouVersionClient(
        HttpClient httpClient,
        IOptions<YouVersionOptions> options,
        IMemoryCache? cache = null,
        ILogger<YouVersionClient>? logger = null)
    {
        _httpClient = httpClient;
        _cache = cache ?? new MemoryCache(new MemoryCacheOptions());
        _logger = logger ?? NullLogger<YouVersionClient>.Instance;
        _options = options.Value;
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.RequestTimeoutSeconds);

        if (!_httpClient.DefaultRequestHeaders.Accept.Any())
        {
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(YouVersionConstants.DefaultAcceptHeader));
        }
    }

    public async Task<VerseOfDayResult> GetVerseOfDayAsync(GetVerseOfDayRequest? request = null, CancellationToken cancellationToken = default)
    {
        var date = request?.Date ?? DateOnly.FromDateTime(DateTime.Now);
        var bibleId = request?.BibleId ?? _options.BibleId;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bibleId);

        var cacheKey = new VerseOfDayCacheKey(date, bibleId);
        if (_cache.TryGetValue(cacheKey, out VerseOfDayResult? cachedResult) && cachedResult is not null)
        {
            return cachedResult;
        }

        var result = await FetchVerseOfDayAsync(date, bibleId, cancellationToken).ConfigureAwait(false);
        _cache.Set(cacheKey, result);
        return result;
    }

    private async Task<VerseOfDayResult> FetchVerseOfDayAsync(DateOnly date, int bibleId, CancellationToken cancellationToken)
    {
        var verseOfDay = await TrySendGetAsync<VerseOfDayResponse>(
            $"verse_of_the_days/{date.DayOfYear}",
            cancellationToken).ConfigureAwait(false);

        if (verseOfDay?.Day != date.DayOfYear || string.IsNullOrWhiteSpace(verseOfDay.PassageId))
        {
            return CreateUnavailableResult(date, bibleId, string.Empty);
        }

        var passageId = verseOfDay.PassageId.Trim();
        var passage = await TryGetPassageTextAsync(
            bibleId,
            passageId,
            cancellationToken).ConfigureAwait(false);

        if (passage is null)
        {
            return CreateUnavailableResult(date, bibleId, passageId);
        }

        var reference = passage.Reference?.Trim() ?? string.Empty;
        var content = NormalizeWhitespace(passage.Content);
        var available = content.Length > 0;

        return new VerseOfDayResult(
            date,
            bibleId,
            passageId,
            reference,
            available ? content : GetMissingContentFallback(reference, passageId),
            available,
            $"\u00A9 YouVersion {date.Year}");
    }

    public Task<Passage> GetPassageTextAsync(int bibleId, string passageId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(passageId);

        return SendGetAsync<Passage>(BuildPassageTextEndpoint(bibleId, passageId), null, cancellationToken);
    }

    public Task<ApiResponsePage<Bible>> GetBiblesAsync(GetBiblesRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.LanguageRanges.Count == 0 || request.LanguageRanges.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("At least one non-empty language range is required.", nameof(request));
        }

        var queryValues = request.LanguageRanges
            .Select(languageRange => new KeyValuePair<string, string?>("language_ranges[]", languageRange))
            .Append(new KeyValuePair<string, string?>("next_page_token", request.NextPageToken))
            .Append(new KeyValuePair<string, string?>("page_size", request.PageSize?.ToString()));
        var query = BuildQuery(queryValues);

        return SendGetAsync<ApiResponsePage<Bible>>($"bibles{query}", null, cancellationToken);
    }

    public Task<Bible> GetBibleAsync(int bibleId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bibleId);
        return SendGetAsync<Bible>($"bibles/{bibleId}", null, cancellationToken);
    }

    public Task<ApiResponsePage<BibleBook>> GetBibleBooksAsync(int bibleId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bibleId);
        return SendGetAsync<ApiResponsePage<BibleBook>>($"bibles/{bibleId}/books", null, cancellationToken);
    }

    public Task<BibleBook> GetBibleBookAsync(int bibleId, string bookUsfm, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookUsfm);
        return SendGetAsync<BibleBook>($"bibles/{bibleId}/books/{UrlEncoder.Default.Encode(bookUsfm)}", null, cancellationToken);
    }

    public Task<ApiResponsePage<BibleChapter>> GetBibleBookChaptersAsync(int bibleId, string bookUsfm, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookUsfm);
        return SendGetAsync<ApiResponsePage<BibleChapter>>($"bibles/{bibleId}/books/{UrlEncoder.Default.Encode(bookUsfm)}/chapters", null, cancellationToken);
    }

    public Task<ApiResponsePage<BibleVerse>> GetBibleBookChapterVersesAsync(int bibleId, string bookUsfm, int chapterNumber, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bibleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookUsfm);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(chapterNumber);

        return SendGetAsync<ApiResponsePage<BibleVerse>>($"bibles/{bibleId}/books/{UrlEncoder.Default.Encode(bookUsfm)}/chapters/{chapterNumber}/verses", null, cancellationToken);
    }

    private async Task<T> SendGetAsync<T>(string endpoint, string? acceptLanguage, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        request.Headers.Add(YouVersionConstants.AppKeyHeader, _options.ApiKey);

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

    private async Task<Passage?> TryGetPassageTextAsync(int bibleId, string passageId, CancellationToken cancellationToken)
        => await TrySendGetAsync<Passage>(BuildPassageTextEndpoint(bibleId, passageId), cancellationToken).ConfigureAwait(false);

    private static string BuildPassageTextEndpoint(int bibleId, string passageId)
    {
        var query = BuildQuery(new Dictionary<string, string?>
        {
            ["format"] = "text",
            ["include_headings"] = "false",
            ["include_notes"] = "false"
        });

        return $"bibles/{bibleId}/passages/{Uri.EscapeDataString(passageId)}{query}";
    }

    private async Task<T?> TrySendGetAsync<T>(string endpoint, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            request.Headers.Add(YouVersionConstants.AppKeyHeader, _options.ApiKey);

            using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "YouVersion request to {Endpoint} returned HTTP status {StatusCode}.",
                    endpoint,
                    (int)response.StatusCode);
                return default;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return JsonSerializer.Deserialize<T>(content, SerializerOptions);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(exception, "YouVersion request to {Endpoint} timed out.", endpoint);
            return default;
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "YouVersion request to {Endpoint} failed.", endpoint);
            return default;
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "YouVersion response from {Endpoint} was not valid JSON.", endpoint);
            return default;
        }
    }

    private static VerseOfDayResult CreateUnavailableResult(DateOnly date, int bibleId, string passageId)
        => new(
            date,
            bibleId,
            passageId,
            string.Empty,
            "Unavailable",
            false,
            $"\u00A9 YouVersion {date.Year}");

    private static string GetMissingContentFallback(string reference, string passageId)
        => reference.Length > 0 ? reference : passageId;

    private static string NormalizeWhitespace(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string BuildQuery(IEnumerable<KeyValuePair<string, string?>> values)
    {
        var items = values
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}")
            .ToArray();

        return items.Length == 0 ? string.Empty : $"?{string.Join("&", items)}";
    }
}
