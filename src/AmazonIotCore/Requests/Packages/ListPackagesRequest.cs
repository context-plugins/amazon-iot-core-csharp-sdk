namespace AmazonIotCore.Requests.Packages;

/// <summary>
/// The inputs of the ListPackages operation.
/// </summary>
public sealed record ListPackagesRequest
{
    /// <summary>
    /// The maximum number of results returned at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
