using Azure.Identity;
using Dotnet.Azure.SDK.Interfaces;
using Dotnet.Azure.SDK.Options;
using Dotnet.Azure.SDK.Repo;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FeatureManagement;

namespace Dotnet.Azure.SDK.Extensions;

public static class AzureAppConfigExtensions
{
    /// <summary>
    /// Adds Azure App Configuration Settings
    /// </summary>
    /// <param name="configurationManager">Application configuration manager instance</param>
    /// <param name="labelFilters">Label filters for configuration settings.  At least one label is required.</param>
    /// <param name="keyFilters">Key filters for configuration settings.  Optional, if <see langword="null"/> or empty, the filter defaults to Any key value</param>
    /// <remarks>
    /// The filters will match provided label filters to each key provided.  If no key is provided, then it will default to Any
    /// and each label will be selected using a key of Any.
    /// </remarks>
    public static void AddAzureAppConfigSettings(this ConfigurationManager configurationManager, HashSet<string> labelFilters, HashSet<string>? keyFilters = null)
    {
        Console.Write("Adding Azure application configuration...");

        AppConfigOptions appConfigOptions = GetOptions(configurationManager);

        Dictionary<string, HashSet<string>> filters = BuildFilters(labelFilters, keyFilters);

        configurationManager.AddAzureAppConfiguration(options =>
        {
            ConnectToAzureAppConfig(options, appConfigOptions);

            // get app config key values without labels
            options.Select(KeyFilter.Any, LabelFilter.Null);

            // get app config key values using key and label filters
            foreach (var filterKey in filters)
            {
                foreach (var labelFilter in filterKey.Value)
                {
                    options.Select(filterKey.Key, labelFilter);
                }
            }
        });

        Console.WriteLine("Complete");
    }

    /// <summary>
    /// Add Azure App Config Feature Flags and register dynamic configuration in the app service.
    /// </summary>
    /// <param name="configurationManager">Application configuration manager instance</param>
    /// <param name="services">Application services collection</param>
    /// <param name="labelFilters">Label filters for configuration settings.  At least one label is required.</param>
    /// <param name="keyFilters">Key filters for configuration settings.  Optional, if <see langword="null"/> or empty, the filter defaults to Any key value.</param>
    /// <param name="cacheExpirationInterval">Feature flag cache expiration interval.  Optional, if <see langword="null"/> the default interval of 30 seconds is used.</param>
    /// <remarks>
    /// Feature flag cache will only refresh when the application receives requests and only when the expiration interval has passed.
    /// </remarks>
    public static void AddAzureAppConfigFeatureFlags(this ConfigurationManager configurationManager, IServiceCollection services, HashSet<string> labelFilters, HashSet<string>? keyFilters = null, TimeSpan? cacheExpirationInterval = null)
    {
        Console.Write("Adding Azure app config feature flags...");

        AppConfigOptions appConfigOptions = GetOptions(configurationManager);

        Dictionary<string, HashSet<string>> filters = BuildFilters(labelFilters, keyFilters);

        configurationManager.AddAzureAppConfiguration(options =>
        {
            ConnectToAzureAppConfig(options, appConfigOptions);

            options.UseFeatureFlags(featureFlagOptions =>
            {
                // get feature flags for any key without labels
                featureFlagOptions.Select(KeyFilter.Any, LabelFilter.Null);

                // get feature flags using key and label filters
                foreach (var filterKey in filters)
                {
                    foreach (var labelFilter in filterKey.Value)
                    {
                        options.Select(filterKey.Key, labelFilter);
                    }
                }

                if (cacheExpirationInterval is not null)
                {
                    featureFlagOptions.SetRefreshInterval(cacheExpirationInterval.Value);
                }
            });
        });

        services.AddFeatureManagement();
        services.AddScoped<IFeatureManagerRepo, FeatureManagerRepo>();

        // register the app to dynamically refresh configuration values
        services.AddAzureAppConfiguration();

        Console.WriteLine("Complete");
    }

    private static AppConfigOptions GetOptions(IConfiguration config)
    {
        var configSettings = config.GetRequiredSection(AppConfigOptions.ConfigKey);

        var options = configSettings.Get<AppConfigOptions>();

        if (options is not null)
        {
            if (string.IsNullOrWhiteSpace(options.ConnectionString) && string.IsNullOrWhiteSpace(options.Endpoint))
            {
                throw new Exception("The App Config `ConnectionString` and `Endpoint` are both missing.  One or other is required.");
            }

            if (!string.IsNullOrWhiteSpace(options.ConnectionString) && !string.IsNullOrWhiteSpace(options.Endpoint))
            {
                throw new Exception("The App Config `ConnectionString` and `Endpoint` are both set.  Only one must be configured.");
            }
        }

        return options!;
    }

    private static Dictionary<string, HashSet<string>> BuildFilters(HashSet<string> labelFilters, HashSet<string>? keyFilters = null)
    {
        if (labelFilters.Count == 0 || labelFilters.All(l => string.IsNullOrWhiteSpace(l)))
        {
            throw new Exception("At least one label is required to retrieve azure app config settings.");
        }

        if (keyFilters is null || keyFilters.Count == 0)
        {
            return new Dictionary<string, HashSet<string>>()
            {
                { KeyFilter.Any, labelFilters }
            };
        }

        Dictionary<string, HashSet<string>> keyLabelFilterDictionary = [];
        foreach (var key in keyFilters)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                keyLabelFilterDictionary.Add(key, labelFilters);
            }
        }

        return keyLabelFilterDictionary;
    }

    private static void ConnectToAzureAppConfig(AzureAppConfigurationOptions options, AppConfigOptions appConfigOptions)
    {
        if (!string.IsNullOrWhiteSpace(appConfigOptions.ConnectionString))
        {
            options.Connect(appConfigOptions.ConnectionString);
        }

        if (!string.IsNullOrWhiteSpace(appConfigOptions.Endpoint))
        {
            // DefaultAzureCredential will try several different authentication methods
            // making it flexible and not requiring different code for different environments
            options.Connect(new Uri(appConfigOptions.Endpoint), new DefaultAzureCredential());
        }
    }
}
