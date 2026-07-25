namespace TripleG3.YouVersion.Requests;

public sealed record GetBiblesRequest(
	IReadOnlyCollection<string> LanguageRanges,
	string? NextPageToken = null,
	int? PageSize = null);
