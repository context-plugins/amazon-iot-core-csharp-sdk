namespace AmazonIotCore.Requests.Indices;

/// <summary>
/// The inputs of the DescribeIndex operation.
/// </summary>
public sealed record DescribeIndexRequest
{
    /// <summary>
    /// The index name.
    /// </summary>
    public required string IndexName { get; init; }
}
