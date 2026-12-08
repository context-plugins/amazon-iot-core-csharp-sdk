namespace AmazonIotCore.Requests.Streams;

/// <summary>
/// The inputs of the DescribeStream operation.
/// </summary>
public sealed record DescribeStreamRequest
{
    /// <summary>
    /// The stream ID.
    /// </summary>
    public required string StreamId { get; init; }
}
