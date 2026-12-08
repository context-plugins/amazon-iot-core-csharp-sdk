namespace AmazonIotCore.Requests.NetworkAnalyzerConfigurationsApi;

/// <summary>
/// The inputs of the ListNetworkAnalyzerConfigurations operation.
/// </summary>
public sealed record ListNetworkAnalyzerConfigurationsRequest
{
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
