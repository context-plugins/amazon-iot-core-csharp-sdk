using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the DeregisterWirelessDevice operation.
/// </summary>
public sealed record DeregisterWirelessDeviceRequest
{
    /// <summary>
    /// The identifier of the wireless device to deregister from AWS IoT Wireless.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The type of wireless device to deregister from AWS IoT Wireless, which can be LoRaWAN or Sidewalk.
    /// </summary>
    public WirelessDeviceType? WirelessDeviceType { get; init; }
}
