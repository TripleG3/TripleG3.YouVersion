namespace TripleG3.YouVersion.IntegrationTests;

internal static class IntegrationTestSettings
{
    private const string ApiKeyVariable = "YOUVERSION_API_KEY";

    public static string GetApiKey()
    {
        var environmentApiKey = Environment.GetEnvironmentVariable(ApiKeyVariable);
        return !string.IsNullOrWhiteSpace(environmentApiKey)
            ? environmentApiKey
            : throw new InvalidOperationException(
                $"Set {ApiKeyVariable} before running manual integration tests.");
    }
}