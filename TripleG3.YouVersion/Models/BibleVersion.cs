using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record BibleVersion(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("abbreviation")] string? Abbreviation,
    [property: JsonPropertyName("local_title")] string? LocalTitle,
    [property: JsonPropertyName("local_abbreviation")] string? LocalAbbreviation,
    [property: JsonPropertyName("copyright_short")] string? CopyrightShort);
