namespace TripleG3.YouVersion.Requests;

public sealed record GetBiblesRequest(string? LanguageRanges = null, string? NextPageToken = null, int? PageSize = null);
