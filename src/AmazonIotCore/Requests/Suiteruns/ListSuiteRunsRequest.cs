namespace AmazonIotCore.Requests.Suiteruns;

/// <summary>
/// The inputs of the ListSuiteRuns operation.
/// </summary>
public sealed record ListSuiteRunsRequest
{
    /// <summary>
    /// Lists the test suite runs of the specified test suite based on suite definition ID.
    /// </summary>
    public string? SuiteDefinitionId { get; init; }

    /// <summary>
    /// Must be passed along with suiteDefinitionId. Lists the test suite runs of the specified test suite based on suite definition version.
    /// </summary>
    public string? SuiteDefinitionVersion { get; init; }

    /// <summary>
    /// The maximum number of results to return at once.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
