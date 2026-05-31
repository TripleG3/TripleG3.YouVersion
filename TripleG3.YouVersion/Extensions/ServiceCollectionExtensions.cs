using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using TripleG3.YouVersion.Abstractions;
using TripleG3.YouVersion.Configuration;
using TripleG3.YouVersion.Internal;

namespace TripleG3.YouVersion.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddYouVersionClient(this IServiceCollection services, Action<YouVersionOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.AddOptions<YouVersionOptions>()
            .Configure(configure)
            .PostConfigure(ValidateOptions);

        RegisterHttpClient(services);
        return services;
    }

    public static IServiceCollection AddYouVersionClient(this IServiceCollection services, YouVersionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return services.AddYouVersionClient(o =>
        {
            o.ApiKey = options.ApiKey;
            o.BaseAddress = options.BaseAddress;
            o.AcceptLanguage = options.AcceptLanguage;
        });
    }

    private static void RegisterHttpClient(IServiceCollection services)
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<YouVersionOptions>, YouVersionOptionsValidator>());
        services.AddHttpClient<IYouVersionClient, YouVersionClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<YouVersionOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseAddress, UriKind.Absolute);
        });
    }

    private static void ValidateOptions(YouVersionOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new OptionsValidationException(nameof(YouVersionOptions), typeof(YouVersionOptions), ["YouVersion API key is required."]);
        }

        if (!Uri.TryCreate(options.BaseAddress, UriKind.Absolute, out _))
        {
            throw new OptionsValidationException(nameof(YouVersionOptions), typeof(YouVersionOptions), ["YouVersion BaseAddress must be an absolute URL."]);
        }
    }
}

internal sealed class YouVersionOptionsValidator : IValidateOptions<YouVersionOptions>
{
    public ValidateOptionsResult Validate(string? name, YouVersionOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            return ValidateOptionsResult.Fail("YouVersion API key is required.");
        }

        if (!Uri.TryCreate(options.BaseAddress, UriKind.Absolute, out _))
        {
            return ValidateOptionsResult.Fail("YouVersion BaseAddress must be an absolute URL.");
        }

        return ValidateOptionsResult.Success;
    }
}
