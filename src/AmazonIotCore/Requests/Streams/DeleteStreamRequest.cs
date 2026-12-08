namespace AmazonIotCore.Requests.Streams;

/// <summary>
/// The inputs of the DeleteStream operation.
/// </summary>
public sealed record DeleteStreamRequest
{
    /// <summary>
    /// The stream ID.
    /// </summary>
    public required string StreamId { get; init; }
}
