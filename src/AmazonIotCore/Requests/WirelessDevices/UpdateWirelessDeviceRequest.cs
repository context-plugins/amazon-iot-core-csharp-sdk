using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the UpdateWirelessDevice operation.
/// </summary>
public sealed record UpdateWirelessDeviceRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }

    public WirelessDevicesRequestUpdateWirelessDevice? Body { get; init; }
}
