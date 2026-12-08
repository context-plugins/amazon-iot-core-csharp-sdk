namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetRetainedMessage operation.
/// </summary>
public sealed record GetRetainedMessageRequest
{
    /// <summary>
    /// The topic name of the retained message to retrieve.
    /// </summary>
    public required string Topic { get; init; }
}
