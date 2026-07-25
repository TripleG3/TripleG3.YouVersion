using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record VerseOfDayResult(
    [property: JsonPropertyName("date")] DateOnly Date,
    [property: JsonPropertyName("bible_id")] int BibleId,
    [property: JsonPropertyName("passage_id")] string PassageId,
    [property: JsonPropertyName("reference")] string Reference,
    [property: JsonPropertyName("content")] string Content,
    [property: JsonPropertyName("available")] bool Available,
    [property: JsonPropertyName("copyright")] string? Copyright);