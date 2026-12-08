namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetWirelessDeviceStatistics operation.
/// </summary>
public sealed record GetWirelessDeviceStatisticsRequest
{
    /// <summary>
    /// The ID of the wireless device for which to get the data.
    /// </summary>
    public required string WirelessDeviceId { get; init; }
}
