namespace AmazonIotCore.Requests.Session;

/// <summary>
/// The inputs of the CancelMulticastGroupSession operation.
/// </summary>
public sealed record CancelMulticastGroupSessionRequest
{
    public required string Id { get; init; }
}
