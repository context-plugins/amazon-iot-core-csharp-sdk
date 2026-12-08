namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the DisassociateWirelessDeviceFromMulticastGroup operation.
/// </summary>
public sealed record DisassociateWirelessDeviceFromMulticastGroupRequest
{
    public required string Id { get; init; }

    public required string WirelessDeviceId { get; init; }
}
