using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.DomainConfigurations;

/// <summary>
/// The inputs of the UpdateDomainConfiguration operation.
/// </summary>
public sealed record UpdateDomainConfigurationRequest
{
    /// <summary>
    /// The name of the domain configuration to be updated.
    /// </summary>
    public required string DomainConfigurationName { get; init; }

    public DomainConfigurationsRequestUpdateDomainConfiguration? Body { get; init; }
}
