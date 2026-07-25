using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Internal;

internal sealed record VerseOfDayResponse(
    [property: JsonPropertyName("day")] int Day,
    [property: JsonPropertyName("passage_id")] string? PassageId);