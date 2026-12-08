namespace AmazonIotCore.Requests.FuotaTasks;

/// <summary>
/// The inputs of the ListFuotaTasks operation.
/// </summary>
public sealed record ListFuotaTasksRequest
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }
}
