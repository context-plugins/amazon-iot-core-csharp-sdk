using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.DomainConfigurations;

/// <summary>
/// The inputs of the CreateDomainConfiguration operation.
/// </summary>
public sealed record CreateDomainConfigurationRequest
{
    /// <summary>
    /// The name of the domain configuration. This value must be unique to a region.
    /// </summary>
    public required string DomainConfigurationName { get; init; }

    public DomainConfigurationsRequest? Body { get; init; }
}
