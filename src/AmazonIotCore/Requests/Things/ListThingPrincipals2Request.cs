namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the ListThingPrincipals2 operation.
/// </summary>
public sealed record ListThingPrincipals2Request
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }
}
