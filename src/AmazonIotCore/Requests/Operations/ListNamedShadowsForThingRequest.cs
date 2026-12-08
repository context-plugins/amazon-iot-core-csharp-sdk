namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the ListNamedShadowsForThing operation.
/// </summary>
public sealed record ListNamedShadowsForThingRequest
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The result page size.
    /// </summary>
    public int? PageSize { get; init; }
}
