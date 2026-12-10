using Dotnet.Azure.SDK.Interfaces;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.FeatureFilters;

namespace Dotnet.Azure.SDK.Repo;

public class FeatureManagerRepo(FeatureManager featureManager) : IFeatureManagerRepo
{
    private readonly FeatureManager _featureManager = featureManager;

    /// <summary>
    /// Get the enabled state of the feature flag.
    /// </summary>
    /// <param name="featureName">Name of the configured feature flag.</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>True if the feature is enabled, otherwise False</returns>
    public async Task<bool> IsEnabledAsync(string featureName, CancellationToken cancellationToken)
    {
        return await _featureManager.IsEnabledAsync(featureName, cancellationToken);
    }

    /// <summary>
    /// Gets the variant value of the feature flag.
    /// </summary>
    /// <param name="featureName">Name of the configured feature flag.</param>
    /// <param name="userId">Id of the current user.</param>
    /// <param name="groups">Groups the current user is assigned.</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Configuration value of the feature variant if not <see langword="null"/></returns>
    public async Task<string?> GetVariantValueAsync(string featureName, CancellationToken cancellationToken, string? userId = null, IEnumerable<string>? groups = null)
    {
        var targetingContext = new TargetingContext
        {
            UserId = userId ?? "",
            Groups = groups ?? []
        };

        // if the feature is disabled, it returns the default variant
        return await GetVariantValueAsync(featureName, targetingContext, cancellationToken);
    }

    /// <summary>
    /// Gets the variant value of the feature flag.
    /// </summary>
    /// <param name="featureName">Name of the configured feature flag.</param>
    /// <param name="targetingContext">Targeting context for evaluating which variant value to return.</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Configuration value of the feature variant if not <see langword="null"/></returns>
    public async Task<string?> GetVariantValueAsync(string featureName, ITargetingContext targetingContext, CancellationToken cancellationToken)
    {
        var variant = await _featureManager.GetVariantAsync(featureName, targetingContext, cancellationToken);

        return variant.Configuration.Value;
    }
}
