using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record BibleBook(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("full_title")] string? FullTitle,
    [property: JsonPropertyName("abbreviation")] string? Abbreviation,
    [property: JsonPropertyName("canon")] string? Canon);
