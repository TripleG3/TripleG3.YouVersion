using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record ApiResponsePage<T>(
    [property: JsonPropertyName("data")] IReadOnlyList<T> Data,
    [property: JsonPropertyName("next_page")] bool? NextPage,
    [property: JsonPropertyName("next_page_token")] string? NextPageToken,
    [property: JsonPropertyName("page_size")] int? PageSize);
