namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the ListScheduledAudits operation.
/// </summary>
public sealed record ListScheduledAuditsRequest
{
    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time. The default is 25.
    /// </summary>
    public int? MaxResults { get; init; }
}
