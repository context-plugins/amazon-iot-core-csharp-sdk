namespace AmazonIotCore.Requests.BillingGroups;

/// <summary>
/// The inputs of the ListBillingGroups operation.
/// </summary>
public sealed record ListBillingGroupsRequest
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Limit the results to billing groups whose names have the given prefix.
    /// </summary>
    public string? NamePrefixFilter { get; init; }
}
