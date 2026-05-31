using Microsoft.Extensions.DependencyInjection;
using TripleG3.YouVersion.Abstractions;
using TripleG3.YouVersion.Configuration;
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
            ApiKey = "token",
            BaseAddress = "https://developers.youversionapi.com/1.0/"
        });

        using var provider = services.BuildServiceProvider();
        var client = provider.GetService<IYouVersionClient>();

        Assert.NotNull(client);
    }
}
