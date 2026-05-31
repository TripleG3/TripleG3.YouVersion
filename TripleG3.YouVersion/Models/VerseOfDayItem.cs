using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record VerseOfDayItem(
    [property: JsonPropertyName("day")] int Day,
    [property: JsonPropertyName("verse")] VerseOfDayVerse? Verse,
    [property: JsonPropertyName("image")] VerseOfDayImage? Image);
