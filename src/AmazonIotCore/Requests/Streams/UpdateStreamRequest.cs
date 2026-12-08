using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Streams;

/// <summary>
/// The inputs of the UpdateStream operation.
/// </summary>
public sealed record UpdateStreamRequest
{
    /// <summary>
    /// The stream ID.
    /// </summary>
    public required string StreamId { get; init; }

    public StreamsRequestUpdateStream? Body { get; init; }
}
