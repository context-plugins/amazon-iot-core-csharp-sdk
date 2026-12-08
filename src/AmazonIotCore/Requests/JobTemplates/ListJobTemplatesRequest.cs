namespace AmazonIotCore.Requests.JobTemplates;

/// <summary>
/// The inputs of the ListJobTemplates operation.
/// </summary>
public sealed record ListJobTemplatesRequest
{
    /// <summary>
    /// The maximum number of results to return in the list.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to use to return the next set of results in the list.
    /// </summary>
    public string? NextToken { get; init; }
}
