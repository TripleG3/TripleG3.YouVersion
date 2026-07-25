namespace TripleG3.YouVersion.IntegrationTests;

[AttributeUsage(AttributeTargets.Method)]
public sealed class ManualIntegrationFactAttribute : FactAttribute
{
    private const string ManualRunVariable = "RUN_YOUVERSION_INTEGRATION_TESTS";

    public ManualIntegrationFactAttribute()
    {
        if (IsContinuousIntegration())
        {
            Skip = "Live YouVersion tests are disabled in CI.";
            return;
        }

        if (!IsEnabled(ManualRunVariable))
        {
            Skip = $"Set {ManualRunVariable}=true to run this live test manually.";
        }
    }

    private static bool IsContinuousIntegration()
        => IsEnabled("CI")
            || IsEnabled("TF_BUILD")
            || IsEnabled("GITHUB_ACTIONS")
            || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("BUILD_BUILDID"))
            || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("JENKINS_URL"))
            || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TEAMCITY_VERSION"));

    private static bool IsEnabled(string variableName)
    {
        var value = Environment.GetEnvironmentVariable(variableName);
        return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "1", StringComparison.Ordinal);
    }
}