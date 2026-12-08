namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the ListRelatedResourcesForAuditFinding operation.
/// </summary>
public sealed record ListRelatedResourcesForAuditFindingRequest
{
    /// <summary>
    /// The finding Id.
    /// </summary>
    public required string FindingId { get; init; }

    /// <summary>
    /// A token that can be used to retrieve the next set of results, or null if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
