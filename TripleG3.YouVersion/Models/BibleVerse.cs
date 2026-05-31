using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record BibleVerse(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("passage_id")] string? PassageId,
    [property: JsonPropertyName("reference")] string? Reference,
    [property: JsonPropertyName("text")] string? Text,
    [property: JsonPropertyName("html")] string? Html);
