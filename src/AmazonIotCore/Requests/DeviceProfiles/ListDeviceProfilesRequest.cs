using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.DeviceProfiles;

/// <summary>
/// The inputs of the ListDeviceProfiles operation.
/// </summary>
public sealed record ListDeviceProfilesRequest
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A filter to list only device profiles that use this type, which can be LoRaWAN or Sidewalk.
    /// </summary>
    public DeviceProfileType? DeviceProfileType { get; init; }
}
