using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Data;

/// <summary>
/// The inputs of the SendDataToWirelessDevice operation.
/// </summary>
public sealed record SendDataToWirelessDeviceRequest
{
    /// <summary>
    /// The ID of the wireless device to receive the data.
    /// </summary>
    public required string Id { get; init; }

    public WirelessDevicesDataRequest? Body { get; init; }
}
