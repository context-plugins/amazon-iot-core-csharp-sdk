namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the ListThingsInBillingGroup2 operation.
/// </summary>
public sealed record ListThingsInBillingGroup2Request
{
    /// <summary>
    /// The name of the billing group.
    /// </summary>
    public required string BillingGroupName { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per request.
    /// </summary>
    public int? MaxResults { get; init; }
}
