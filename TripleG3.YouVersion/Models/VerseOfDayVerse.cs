using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record VerseOfDayVerse(
    [property: JsonPropertyName("human_reference")] string? HumanReference,
    [property: JsonPropertyName("usfms")] IReadOnlyList<string>? Usfms,
    [property: JsonPropertyName("url")] string? Url,
    [property: JsonPropertyName("text")] string? Text,
    [property: JsonPropertyName("html")] string? Html);
