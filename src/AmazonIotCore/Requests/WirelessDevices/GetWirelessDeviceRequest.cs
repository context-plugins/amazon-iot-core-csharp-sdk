using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the GetWirelessDevice operation.
/// </summary>
public sealed record GetWirelessDeviceRequest
{
    /// <summary>
    /// The identifier of the wireless device to get.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The type of identifier used in identifier.
    /// </summary>
    public required IdentifierTypeAwsIoTWirelessDevicesApi IdentifierType { get; init; }
}
