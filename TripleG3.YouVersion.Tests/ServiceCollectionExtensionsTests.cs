using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TripleG3.YouVersion.Abstractions;
using TripleG3.YouVersion.Configuration;
using TripleG3.YouVersion.Constants;
using TripleG3.YouVersion.Extensions;

namespace TripleG3.YouVersion.Tests;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddYouVersionClient_RegistersIYouVersionClient()
    {
        var services = new ServiceCollection();
        services.AddYouVersionClient(new YouVersionOptions
        {
            ApiKey = "token"
        });

        using var provider = services.BuildServiceProvider();
        var client = provider.GetService<IYouVersionClient>();

        Assert.NotNull(client);
    }

    [Fact]
    public void YouVersionOptions_UsesContractDefaults()
    {
        var options = new YouVersionOptions();

        Assert.Equal("https://api.youversion.com/v1/", options.BaseAddress);
        Assert.Equal(206, options.BibleId);
        Assert.Equal(4, options.ConnectTimeoutSeconds);
        Assert.Equal(6, options.RequestTimeoutSeconds);
    }

    [Fact]
    public void AddYouVersionClient_UsesContractEnvironmentVariables()
    {
        var originalLighthouseApiKey = Environment.GetEnvironmentVariable(YouVersionConstants.LighthouseApiKeyEnvironmentVariable);
        var originalApiKey = Environment.GetEnvironmentVariable(YouVersionConstants.ApiKeyEnvironmentVariable);
        var originalBibleId = Environment.GetEnvironmentVariable(YouVersionConstants.BibleIdEnvironmentVariable);

        try
        {
            Environment.SetEnvironmentVariable(YouVersionConstants.LighthouseApiKeyEnvironmentVariable, "lighthouse-token");
            Environment.SetEnvironmentVariable(YouVersionConstants.ApiKeyEnvironmentVariable, "fallback-token");
            Environment.SetEnvironmentVariable(YouVersionConstants.BibleIdEnvironmentVariable, "42");

            var services = new ServiceCollection();
            services.AddYouVersionClient();

            using var provider = services.BuildServiceProvider();
            var options = provider.GetRequiredService<IOptions<YouVersionOptions>>().Value;

            Assert.Equal("fallback-token", options.ApiKey);
            Assert.Equal(42, options.BibleId);
        }
        finally
        {
            Environment.SetEnvironmentVariable(YouVersionConstants.LighthouseApiKeyEnvironmentVariable, originalLighthouseApiKey);
            Environment.SetEnvironmentVariable(YouVersionConstants.ApiKeyEnvironmentVariable, originalApiKey);
            Environment.SetEnvironmentVariable(YouVersionConstants.BibleIdEnvironmentVariable, originalBibleId);
        }
    }
}
