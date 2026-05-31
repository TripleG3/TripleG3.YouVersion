using TripleG3.YouVersion.Enums;

namespace TripleG3.YouVersion.Extensions;

public static class YouVersionImageLanguageExtensions
{
    public static string ToLanguageTag(this YouVersionImageLanguage language) => language switch
    {
        YouVersionImageLanguage.ZhCn => "zh_CN",
        YouVersionImageLanguage.ZhTw => "zh_TW",
        _ => language.ToString().ToLowerInvariant()
    };
}
