namespace AmazonIotCore.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceOperationRequest
{
    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
