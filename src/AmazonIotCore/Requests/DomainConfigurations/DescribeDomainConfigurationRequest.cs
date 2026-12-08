namespace AmazonIotCore.Requests.DomainConfigurations;

/// <summary>
/// The inputs of the DescribeDomainConfiguration operation.
/// </summary>
public sealed record DescribeDomainConfigurationRequest
{
    /// <summary>
    /// The name of the domain configuration.
    /// </summary>
    public required string DomainConfigurationName { get; init; }
}
