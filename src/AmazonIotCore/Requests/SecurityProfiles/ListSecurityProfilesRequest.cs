namespace AmazonIotCore.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the ListSecurityProfiles operation.
/// </summary>
public sealed record ListSecurityProfilesRequest
{
    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A filter to limit results to the security profiles that use the defined dimension. Cannot be used with metricName
    /// </summary>
    public string? DimensionName { get; init; }

    /// <summary>
    /// The name of the custom metric. Cannot be used with dimensionName.
    /// </summary>
    public string? MetricName { get; init; }
}
