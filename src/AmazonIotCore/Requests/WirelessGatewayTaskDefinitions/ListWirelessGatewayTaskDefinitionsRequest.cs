using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.WirelessGatewayTaskDefinitions;

/// <summary>
/// The inputs of the ListWirelessGatewayTaskDefinitions operation.
/// </summary>
public sealed record ListWirelessGatewayTaskDefinitionsRequest
{
    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// A filter to list only the wireless gateway task definitions that use this task definition type.
    /// </summary>
    public TaskDefinitionType? TaskDefinitionType { get; init; }
}
