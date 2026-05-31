using TripleG3.YouVersion.Models;
using TripleG3.YouVersion.Requests;

namespace TripleG3.YouVersion.Abstractions;

public interface IYouVersionClient
{
    Task<ApiResponsePage<BibleVersion>> GetVersionsAsync(GetVersionsRequest? request = null, CancellationToken cancellationToken = default);
    Task<VerseOfDayItem> GetVerseOfDayAsync(int dayOfYear, GetVerseOfDayRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<VerseOfDayItem>> GetVerseOfDayPageAsync(GetVerseOfDayPageRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<Bible>> GetBiblesAsync(GetBiblesRequest? request = null, CancellationToken cancellationToken = default);
    Task<Bible> GetBibleAsync(string bibleId, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<BibleBook>> GetBibleBooksAsync(string bibleId, CancellationToken cancellationToken = default);
    Task<BibleBook> GetBibleBookAsync(string bibleId, string bookUsfm, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<BibleChapter>> GetBibleBookChaptersAsync(string bibleId, string bookUsfm, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<BibleVerse>> GetBibleBookChapterVersesAsync(string bibleId, string bookUsfm, int chapterNumber, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<Highlight>> GetHighlightsAsync(GetHighlightsRequest request, CancellationToken cancellationToken = default);
}
