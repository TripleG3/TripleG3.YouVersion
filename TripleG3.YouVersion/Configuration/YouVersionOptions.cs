namespace TripleG3.YouVersion.Configuration;

public sealed class YouVersionOptions
{
    public const string SectionName = "YouVersion";
    public string BaseAddress { get; set; } = "https://developers.youversionapi.com/1.0/";
    public string ApiKey { get; set; } = string.Empty;
    public string? AcceptLanguage { get; set; }
}
