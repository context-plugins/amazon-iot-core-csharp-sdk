namespace AmazonIotCore.Requests.SecurityProfilesForTarget;

/// <summary>
/// The inputs of the ListSecurityProfilesForTarget operation.
/// </summary>
public sealed record ListSecurityProfilesForTargetRequest
{
    /// <summary>
    /// The ARN of the target (thing group) whose attached security profiles you want to get.
    /// </summary>
    public required string SecurityProfileTargetArn { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If true, return child groups too.
    /// </summary>
    public bool? Recursive { get; init; }
}
