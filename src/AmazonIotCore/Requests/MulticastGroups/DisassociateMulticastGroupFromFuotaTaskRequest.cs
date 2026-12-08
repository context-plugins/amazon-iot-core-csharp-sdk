namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the DisassociateMulticastGroupFromFuotaTask operation.
/// </summary>
public sealed record DisassociateMulticastGroupFromFuotaTaskRequest
{
    public required string Id { get; init; }

    public required string MulticastGroupId { get; init; }
}
