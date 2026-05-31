namespace TripleG3.YouVersion.Requests;

public sealed record GetVerseOfDayPageRequest(int VersionId, int? Page = null, int? PageSize = null, string? Fields = null, string? AcceptLanguage = null);
