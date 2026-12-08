namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the ListThingGroupsForThing2 operation.
/// </summary>
public sealed record ListThingGroupsForThing2Request
{
    /// <summary>
    /// The thing name.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
