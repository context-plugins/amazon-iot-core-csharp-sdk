using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Session;

/// <summary>
/// The inputs of the StartMulticastGroupSession operation.
/// </summary>
public sealed record StartMulticastGroupSessionRequest
{
    public required string Id { get; init; }

    public MulticastGroupsSessionRequest? Body { get; init; }
}
