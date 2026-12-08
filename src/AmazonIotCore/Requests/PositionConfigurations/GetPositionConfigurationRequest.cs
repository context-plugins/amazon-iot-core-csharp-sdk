using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.PositionConfigurations;

/// <summary>
/// The inputs of the GetPositionConfiguration operation.
/// </summary>
public sealed record GetPositionConfigurationRequest
{
    /// <summary>
    /// Resource identifier used in a position configuration.
    /// </summary>
    public required string ResourceIdentifier { get; init; }

    /// <summary>
    /// Resource type of the resource for which position configuration is retrieved.
    /// </summary>
    public required ResourceTypeVariantUnjwsy ResourceType { get; init; }
}
