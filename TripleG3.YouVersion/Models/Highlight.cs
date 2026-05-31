using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record Highlight(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("bible_id")] string? BibleId,
    [property: JsonPropertyName("passage_id")] string? PassageId,
    [property: JsonPropertyName("color")] string? Color);
