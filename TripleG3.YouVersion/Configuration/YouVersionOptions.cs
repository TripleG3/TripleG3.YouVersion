namespace TripleG3.YouVersion.Configuration;

public sealed class YouVersionOptions
{
    public const string SectionName = "YouVersion";
    public string BaseAddress { get; set; } = "https://api.youversion.com/v1/";
    public string ApiKey { get; set; } = string.Empty;
    public int BibleId { get; set; } = Constants.YouVersionConstants.DefaultBibleId;
    public int ConnectTimeoutSeconds { get; set; } = Constants.YouVersionConstants.ConnectTimeoutSeconds;
    public int RequestTimeoutSeconds { get; set; } = Constants.YouVersionConstants.RequestTimeoutSeconds;
    public string? AcceptLanguage { get; set; }
}
