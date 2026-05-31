namespace TripleG3.YouVersion.Requests;

public sealed record GetVersionsRequest(string? Fields = null, int? PageSize = null, string? NextPageToken = null);
