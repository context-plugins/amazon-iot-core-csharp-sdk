namespace AmazonIotCore.Requests.Indices;

/// <summary>
/// The inputs of the ListIndices operation.
/// </summary>
public sealed record ListIndicesRequest
{
    /// <summary>
    /// The token used to get the next set of results, or null if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
