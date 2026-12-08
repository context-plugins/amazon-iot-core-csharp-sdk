using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Streams;

/// <summary>
/// The inputs of the CreateStream operation.
/// </summary>
public sealed record CreateStreamRequest
{
    /// <summary>
    /// The stream ID.
    /// </summary>
    public required string StreamId { get; init; }

    public StreamsRequest? Body { get; init; }
}
