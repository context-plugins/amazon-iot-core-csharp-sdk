using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the AssociateWirelessDeviceWithMulticastGroup operation.
/// </summary>
public sealed record AssociateWirelessDeviceWithMulticastGroupRequest
{
    public required string Id { get; init; }

    public MulticastGroupsWirelessDeviceRequest? Body { get; init; }
}
