namespace AmazonIotCore.Requests.Dimensions;

/// <summary>
/// The inputs of the ListDimensions operation.
/// </summary>
public sealed record ListDimensionsRequest
{
    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to retrieve at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
