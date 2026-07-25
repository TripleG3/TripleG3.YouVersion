using TripleG3.YouVersion.Models;
using TripleG3.YouVersion.Requests;

namespace TripleG3.YouVersion.Abstractions;

public interface IYouVersionClient
{
    Task<VerseOfDayResult> GetVerseOfDayAsync(GetVerseOfDayRequest? request = null, CancellationToken cancellationToken = default);
    Task<Passage> GetPassageTextAsync(int bibleId, string passageId, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<Bible>> GetBiblesAsync(GetBiblesRequest request, CancellationToken cancellationToken = default);
    Task<Bible> GetBibleAsync(int bibleId, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<BibleBook>> GetBibleBooksAsync(int bibleId, CancellationToken cancellationToken = default);
    Task<BibleBook> GetBibleBookAsync(int bibleId, string bookUsfm, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<BibleChapter>> GetBibleBookChaptersAsync(int bibleId, string bookUsfm, CancellationToken cancellationToken = default);
    Task<ApiResponsePage<BibleVerse>> GetBibleBookChapterVersesAsync(int bibleId, string bookUsfm, int chapterNumber, CancellationToken cancellationToken = default);
}
