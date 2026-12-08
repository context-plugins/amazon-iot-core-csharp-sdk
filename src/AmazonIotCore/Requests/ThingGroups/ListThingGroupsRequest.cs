namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the ListThingGroups operation.
/// </summary>
public sealed record ListThingGroupsRequest
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A filter that limits the results to those with the specified parent group.
    /// </summary>
    public string? ParentGroup { get; init; }

    /// <summary>
    /// A filter that limits the results to those with the specified name prefix.
    /// </summary>
    public string? NamePrefixFilter { get; init; }

    /// <summary>
    /// If true, return child groups as well.
    /// </summary>
    public bool? Recursive { get; init; }
}
