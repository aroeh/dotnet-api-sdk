using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Dotnet.API.SDK.Interfaces;

public interface IApiHealthCheck : IHealthCheck
{
    /// <summary>
    /// Name of the health check instance registration.  The registration name identifies the service in health results.
    /// </summary>
    string RegistrationName { get; }

    /// <summary>
    /// Optional tags mapped to health check endpoints to filter results.  Tags mapped to enpdoints will filter to only those results.
    /// </summary>
    string[]? Tags { get; }

    /// <summary>
    /// Optional health status to use when returning a failure status on results.
    /// </summary>
    HealthStatus? FailureStatus { get; }

    /// <summary>
    /// Optional timeout for the health check results.
    /// </summary>
    TimeSpan? Timeout { get; }
}
