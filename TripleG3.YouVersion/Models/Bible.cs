using System.Text.Json.Serialization;

namespace TripleG3.YouVersion.Models;

public sealed record Bible(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("abbreviation")] string? Abbreviation,
    [property: JsonPropertyName("localized_abbreviation")] string? LocalizedAbbreviation,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("localized_title")] string? LocalizedTitle,
    [property: JsonPropertyName("language_tag")] string? LanguageTag,
    [property: JsonPropertyName("youversion_deep_link")] string? YouVersionDeepLink,
    [property: JsonPropertyName("publisher_url")] string? PublisherUrl,
    [property: JsonPropertyName("copyright")] string? Copyright,
    [property: JsonPropertyName("books")] IReadOnlyList<string>? Books,
    [property: JsonPropertyName("promotional_content")] string? PromotionalContent,
    [property: JsonPropertyName("info")] string? Info,
    [property: JsonPropertyName("organization_id")] string? OrganizationId);
