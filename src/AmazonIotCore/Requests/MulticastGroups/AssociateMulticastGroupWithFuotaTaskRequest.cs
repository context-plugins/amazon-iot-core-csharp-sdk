using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.MulticastGroups;

/// <summary>
/// The inputs of the AssociateMulticastGroupWithFuotaTask operation.
/// </summary>
public sealed record AssociateMulticastGroupWithFuotaTaskRequest
{
    public required string Id { get; init; }

    public FuotaTasksMulticastGroupRequest? Body { get; init; }
}
