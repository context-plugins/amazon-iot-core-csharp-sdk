using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.PositionConfigurations;

/// <summary>
/// The inputs of the ListPositionConfigurations operation.
/// </summary>
public sealed record ListPositionConfigurationsRequest
{
    /// <summary>
    /// Resource type for which position configurations are listed.
    /// </summary>
    public ResourceTypeVariantUnjwsy? ResourceType { get; init; }

    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
