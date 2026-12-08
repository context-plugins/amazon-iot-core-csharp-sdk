using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the AssociateWirelessDeviceWithFuotaTask operation.
/// </summary>
public sealed record AssociateWirelessDeviceWithFuotaTaskRequest
{
    public required string Id { get; init; }

    public FuotaTasksWirelessDeviceRequest? Body { get; init; }
}
