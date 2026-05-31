namespace TripleG3.YouVersion.Requests;

public sealed record GetVerseOfDayRequest(int VersionId, string? Fields = null, string? AcceptLanguage = null);
