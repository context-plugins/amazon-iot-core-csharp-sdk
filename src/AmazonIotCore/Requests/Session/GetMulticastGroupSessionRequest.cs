namespace AmazonIotCore.Requests.Session;

/// <summary>
/// The inputs of the GetMulticastGroupSession operation.
/// </summary>
public sealed record GetMulticastGroupSessionRequest
{
    public required string Id { get; init; }
}
