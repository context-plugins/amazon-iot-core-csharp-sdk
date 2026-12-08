using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the CreateWirelessDevice operation.
/// </summary>
public sealed record CreateWirelessDeviceRequest
{
    public WirelessDevicesRequest? Body { get; init; }
}
