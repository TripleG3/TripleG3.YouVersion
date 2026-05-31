using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record BibleChapter(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("passage_id")] string? PassageId,
    [property: JsonPropertyName("title")] string? Title);
