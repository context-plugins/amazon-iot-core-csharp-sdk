namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the DeleteMulticastGroup operation.
/// </summary>
public sealed record DeleteMulticastGroupRequest
{
    public required string Id { get; init; }
}
