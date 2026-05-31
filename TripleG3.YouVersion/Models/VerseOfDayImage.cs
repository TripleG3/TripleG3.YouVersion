using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record VerseOfDayImage(
    [property: JsonPropertyName("url")] string? Url,
    [property: JsonPropertyName("attribution")] string? Attribution);
