namespace AmazonIotCore.Requests.Suitedefinitions;

/// <summary>
/// The inputs of the ListSuiteDefinitions operation.
/// </summary>
public sealed record ListSuiteDefinitionsRequest
{
    /// <summary>
    /// The maximum number of results to return at once.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used to get the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
