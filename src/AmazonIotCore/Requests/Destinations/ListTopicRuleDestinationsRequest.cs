namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the ListTopicRuleDestinations operation.
/// </summary>
public sealed record ListTopicRuleDestinationsRequest
{
    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
