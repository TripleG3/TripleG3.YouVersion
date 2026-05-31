namespace TripleG3.YouVersion.Requests;

public sealed record GetHighlightsRequest(string BibleId, string PassageId, string? NextPageToken = null, int? PageSize = null);
