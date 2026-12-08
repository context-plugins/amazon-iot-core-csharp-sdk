namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the ListMulticastGroups operation.
/// </summary>
public sealed record ListMulticastGroupsRequest
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }
}
