namespace AmazonIotCore.Requests.FleetMetrics;

/// <summary>
/// The inputs of the ListFleetMetrics2 operation.
/// </summary>
public sealed record ListFleetMetrics2Request
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }
}
