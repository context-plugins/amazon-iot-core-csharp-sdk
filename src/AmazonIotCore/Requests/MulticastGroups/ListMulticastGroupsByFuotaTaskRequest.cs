namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the ListMulticastGroupsByFuotaTask operation.
/// </summary>
public sealed record ListMulticastGroupsByFuotaTaskRequest
{
    public required string Id { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }
}
