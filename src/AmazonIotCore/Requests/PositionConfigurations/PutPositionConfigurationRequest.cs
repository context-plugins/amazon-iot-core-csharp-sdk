using AmazonIotCore.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.PositionConfigurations;

/// <summary>
/// The inputs of the PutPositionConfiguration operation.
/// </summary>
public sealed record PutPositionConfigurationRequest
{
    /// <summary>
    /// Resource identifier used to update the position configuration.
    /// </summary>
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// Resource type of the resource for which you want to update the position configuration.
    /// </summary>
    public required ResourceTypeVariantUnjwsy ResourceType { get; init; }

    public PositionConfigurationsRequest? Body { get; init; }
}
