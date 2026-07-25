using Microsoft.Extensions.DependencyInjection;
using TripleG3.YouVersion.Abstractions;
using TripleG3.YouVersion.Extensions;
using TripleG3.YouVersion.Requests;

namespace TripleG3.YouVersion.IntegrationTests;

[Trait("Category", "ManualIntegration")]
public sealed class YouVersionApiIntegrationTests : IDisposable
{
    private const int BibleId = 206;
    private const string BookId = "JHN";
    private const int ChapterNumber = 3;
    private const string PassageId = "JHN.3.16";

    private readonly IYouVersionClient _client;
    private readonly ServiceProvider _serviceProvider;

    public YouVersionApiIntegrationTests()
    {
        var services = new ServiceCollection();
        services.AddYouVersionClient(options =>
        {
            options.ApiKey = IntegrationTestSettings.GetApiKey();
            options.BibleId = BibleId;
        });

        _serviceProvider = services.BuildServiceProvider();
        _client = _serviceProvider.GetRequiredService<IYouVersionClient>();
    }

    [ManualIntegrationFact]
    public async Task GetVerseOfDayAsync_ReturnsPassageText()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);

        var result = await _client.GetVerseOfDayAsync(new GetVerseOfDayRequest(today, BibleId));

        Assert.Equal(today, result.Date);
        Assert.Equal(BibleId, result.BibleId);
        Assert.True(result.Available);
        Assert.False(string.IsNullOrWhiteSpace(result.PassageId));
        Assert.False(string.IsNullOrWhiteSpace(result.Reference));
        Assert.False(string.IsNullOrWhiteSpace(result.Content));
    }

    [ManualIntegrationFact]
    public async Task GetBiblesAsync_ReturnsBibles()
    {
        var response = await _client.GetBiblesAsync(new GetBiblesRequest(["en"], PageSize: 1));

        Assert.NotEmpty(response.Data);
        Assert.All(response.Data, bible => Assert.True(bible.Id > 0));
    }

    [ManualIntegrationFact]
    public async Task GetBibleAsync_ReturnsRequestedBible()
    {
        var bible = await _client.GetBibleAsync(BibleId);

        Assert.Equal(BibleId, bible.Id);
    }

    [ManualIntegrationFact]
    public async Task GetPassageTextAsync_ReturnsPassageText()
    {
        var passage = await _client.GetPassageTextAsync(BibleId, PassageId);

        Assert.Equal(PassageId, passage.Id);
        Assert.False(string.IsNullOrWhiteSpace(passage.Reference));
        Assert.False(string.IsNullOrWhiteSpace(passage.Content));
    }

    [ManualIntegrationFact]
    public async Task GetBibleBooksAsync_ReturnsBooks()
    {
        var response = await _client.GetBibleBooksAsync(BibleId);

        Assert.NotEmpty(response.Data);
        Assert.All(response.Data, book => Assert.False(string.IsNullOrWhiteSpace(book.Id)));
    }

    [ManualIntegrationFact]
    public async Task GetBibleBookAsync_ReturnsRequestedBook()
    {
        var book = await _client.GetBibleBookAsync(BibleId, BookId);

        Assert.Equal(BookId, book.Id);
    }

    [ManualIntegrationFact]
    public async Task GetBibleBookChaptersAsync_ReturnsChapters()
    {
        var response = await _client.GetBibleBookChaptersAsync(BibleId, BookId);

        Assert.NotEmpty(response.Data);
        Assert.All(response.Data, chapter => Assert.False(string.IsNullOrWhiteSpace(chapter.Id)));
    }

    [ManualIntegrationFact]
    public async Task GetBibleBookChapterVersesAsync_ReturnsVerses()
    {
        var response = await _client.GetBibleBookChapterVersesAsync(BibleId, BookId, ChapterNumber);

        Assert.NotEmpty(response.Data);
        Assert.All(response.Data, verse => Assert.False(string.IsNullOrWhiteSpace(verse.Id)));
    }

    public void Dispose()
        => _serviceProvider.Dispose();
}