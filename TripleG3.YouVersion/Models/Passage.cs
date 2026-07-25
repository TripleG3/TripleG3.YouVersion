using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record Passage(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("content")] string? Content,
    [property: JsonPropertyName("reference")] string? Reference);