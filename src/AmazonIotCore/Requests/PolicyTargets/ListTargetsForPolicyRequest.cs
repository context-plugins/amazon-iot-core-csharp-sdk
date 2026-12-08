namespace AmazonIotCore.Requests.PolicyTargets;

/// <summary>
/// The inputs of the ListTargetsForPolicy operation.
/// </summary>
public sealed record ListTargetsForPolicyRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    public required string PolicyName { get; init; }

    /// <summary>
    /// A marker used to get the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? PageSize { get; init; }
}
