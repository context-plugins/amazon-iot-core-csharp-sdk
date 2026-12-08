using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the AssociateWirelessDeviceWithFuotaTask2 operation.
/// </summary>
public sealed record AssociateWirelessDeviceWithFuotaTask2Request
{
    public required string Id { get; init; }

    public FuotaTasksWirelessDeviceRequest? Body { get; init; }
}
