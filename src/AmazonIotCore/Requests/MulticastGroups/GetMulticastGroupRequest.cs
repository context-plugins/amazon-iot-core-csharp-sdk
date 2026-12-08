namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the GetMulticastGroup operation.
/// </summary>
public sealed record GetMulticastGroupRequest
{
    public required string Id { get; init; }
}
