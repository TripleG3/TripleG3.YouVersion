using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using TripleG3.YouVersion.Abstractions;
using TripleG3.YouVersion.Configuration;
using TripleG3.YouVersion.Constants;
using TripleG3.YouVersion.Internal;

namespace TripleG3.YouVersion.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddYouVersionClient(this IServiceCollection services)
        => services.AddYouVersionClient(static _ => { });

    public static IServiceCollection AddYouVersionClient(this IServiceCollection services, Action<YouVersionOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.AddOptions<YouVersionOptions>()
            .Configure(configure)
            .PostConfigure(ApplyEnvironmentConfiguration);

        services.AddMemoryCache();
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
            o.BibleId = options.BibleId;
            o.ConnectTimeoutSeconds = options.ConnectTimeoutSeconds;
            o.RequestTimeoutSeconds = options.RequestTimeoutSeconds;
            o.AcceptLanguage = options.AcceptLanguage;
        });
    }

    private static void RegisterHttpClient(IServiceCollection services)
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<YouVersionOptions>, YouVersionOptionsValidator>());
        services.AddHttpClient<IYouVersionClient, YouVersionClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<YouVersionOptions>>().Value;
            var normalizedBaseAddress = options.BaseAddress.EndsWith("/", StringComparison.Ordinal)
                ? options.BaseAddress
                : $"{options.BaseAddress}/";

            client.BaseAddress = new Uri(normalizedBaseAddress, UriKind.Absolute);
            client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds);
        }).ConfigurePrimaryHttpMessageHandler(provider =>
        {
            var options = provider.GetRequiredService<IOptions<YouVersionOptions>>().Value;
            return new SocketsHttpHandler
            {
                ConnectTimeout = TimeSpan.FromSeconds(options.ConnectTimeoutSeconds)
            };
        });
    }

    private static void ApplyEnvironmentConfiguration(YouVersionOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            var apiKey = Environment.GetEnvironmentVariable(YouVersionConstants.ApiKeyEnvironmentVariable);
            var lighthouseApiKey = Environment.GetEnvironmentVariable(YouVersionConstants.LighthouseApiKeyEnvironmentVariable);
            options.ApiKey = !string.IsNullOrWhiteSpace(apiKey)
                ? apiKey
                : lighthouseApiKey ?? string.Empty;
        }

        var configuredBibleId = Environment.GetEnvironmentVariable(YouVersionConstants.BibleIdEnvironmentVariable);
        if (options.BibleId == YouVersionConstants.DefaultBibleId && !string.IsNullOrWhiteSpace(configuredBibleId))
        {
            options.BibleId = int.TryParse(configuredBibleId, NumberStyles.None, CultureInfo.InvariantCulture, out var bibleId)
                ? bibleId
                : 0;
        }
    }
}

internal sealed class YouVersionOptionsValidator : IValidateOptions<YouVersionOptions>
{
    public ValidateOptionsResult Validate(string? name, YouVersionOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            failures.Add("YouVersion API key is required.");
        }

        if (!Uri.TryCreate(options.BaseAddress, UriKind.Absolute, out var baseAddress)
            || (baseAddress.Scheme != Uri.UriSchemeHttps && baseAddress.Scheme != Uri.UriSchemeHttp))
        {
            failures.Add("YouVersion BaseAddress must be an absolute HTTP or HTTPS URL.");
        }

        if (options.BibleId <= 0)
        {
            failures.Add("YouVersion BibleId must be greater than zero.");
        }

        if (options.ConnectTimeoutSeconds <= 0)
        {
            failures.Add("YouVersion ConnectTimeoutSeconds must be greater than zero.");
        }

        if (options.RequestTimeoutSeconds <= 0)
        {
            failures.Add("YouVersion RequestTimeoutSeconds must be greater than zero.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
