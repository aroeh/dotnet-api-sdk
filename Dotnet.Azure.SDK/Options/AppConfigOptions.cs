namespace Dotnet.Azure.SDK.Options;

/// <summary>
/// Definition for Azure App Config Options.
/// </summary>
public record AppConfigOptions
{
    /// <summary>
    /// Key/Property value to read options from app settings configuration.
    /// </summary>
    public const string ConfigKey = "AppConfiguration";

    /// <summary>
    /// Azure App Config Connection string.
    /// </summary>
    public string? ConnectionString { get; set; }
    
    /// <summary>
    /// Azure App Config Endpoint.
    /// </summary>
    public string? Endpoint { get; set; }
}
