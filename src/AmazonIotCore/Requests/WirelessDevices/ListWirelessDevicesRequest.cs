using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.WirelessDevices;

/// <summary>
/// The inputs of the ListWirelessDevices operation.
/// </summary>
public sealed record ListWirelessDevicesRequest
{
    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// A filter to list only the wireless devices that use as uplink destination.
    /// </summary>
    public string? DestinationName { get; init; }

    /// <summary>
    /// A filter to list only the wireless devices that use this device profile.
    /// </summary>
    public string? DeviceProfileId { get; init; }

    /// <summary>
    /// A filter to list only the wireless devices that use this service profile.
    /// </summary>
    public string? ServiceProfileId { get; init; }

    /// <summary>
    /// A filter to list only the wireless devices that use this wireless device type.
    /// </summary>
    public WirelessDeviceType? WirelessDeviceType { get; init; }

    public string? FuotaTaskId { get; init; }

    public string? MulticastGroupId { get; init; }
}
