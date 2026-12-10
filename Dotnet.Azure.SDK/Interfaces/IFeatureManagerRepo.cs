using Microsoft.FeatureManagement.FeatureFilters;

namespace Dotnet.Azure.SDK.Interfaces;

public interface IFeatureManagerRepo
{
    /// <summary>
    /// Get the enabled state of the feature flag.
    /// </summary>
    /// <param name="featureName">Name of the configured feature flag.</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>True if the feature is enabled, otherwise False</returns>
    Task<bool> IsEnabledAsync(string featureName, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the variant value of the feature flag.
    /// </summary>
    /// <param name="featureName">Name of the configured feature flag.</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <param name="userId">Id of the current user.</param>
    /// <param name="groups">Groups the current user is assigned.</param>
    /// <returns>Configuration value of the feature variant if not <see langword="null"/></returns>
    Task<string?> GetVariantValueAsync(string featureName, CancellationToken cancellationToken, string? userId = null, IEnumerable<string>? groups = null);

    /// <summary>
    /// Gets the variant value of the feature flag.
    /// </summary>
    /// <param name="featureName">Name of the configured feature flag.</param>
    /// <param name="targetingContext">Targeting context for evaluating which variant value to return.</param>
    /// <param name="cancellationToken">Token for handling cancellation requests</param>
    /// <returns>Configuration value of the feature variant if not <see langword="null"/></returns>
    Task<string?> GetVariantValueAsync(string featureName, ITargetingContext targetingContext, CancellationToken cancellationToken);
}
