using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the AssociateMulticastGroupWithFuotaTask2 operation.
/// </summary>
public sealed record AssociateMulticastGroupWithFuotaTask2Request
{
    public required string Id { get; init; }

    public FuotaTasksMulticastGroupRequest? Body { get; init; }
}
