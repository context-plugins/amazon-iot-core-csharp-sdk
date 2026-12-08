using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the AssociateWirelessDeviceWithMulticastGroup2 operation.
/// </summary>
public sealed record AssociateWirelessDeviceWithMulticastGroup2Request
{
    public required string Id { get; init; }

    public MulticastGroupsWirelessDeviceRequest? Body { get; init; }
}
