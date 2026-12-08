namespace AmazonIotCore.Requests.DomainConfigurations;

/// <summary>
/// The inputs of the DeleteDomainConfiguration operation.
/// </summary>
public sealed record DeleteDomainConfigurationRequest
{
    /// <summary>
    /// The name of the domain configuration to be deleted.
    /// </summary>
    public required string DomainConfigurationName { get; init; }
}
