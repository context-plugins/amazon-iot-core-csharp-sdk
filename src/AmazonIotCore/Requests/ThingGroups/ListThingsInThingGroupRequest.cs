namespace AmazonIotCore.Requests.ThingGroups;

/// <summary>
/// The inputs of the ListThingsInThingGroup operation.
/// </summary>
public sealed record ListThingsInThingGroupRequest
{
    /// <summary>
    /// The thing group name.
    /// </summary>
    public required string ThingGroupName { get; init; }

    /// <summary>
    /// When true, list things in this thing group and in all child groups as well.
    /// </summary>
    public bool? Recursive { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
