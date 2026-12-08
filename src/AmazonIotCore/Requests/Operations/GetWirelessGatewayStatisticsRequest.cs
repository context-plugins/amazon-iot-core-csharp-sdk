namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetWirelessGatewayStatistics operation.
/// </summary>
public sealed record GetWirelessGatewayStatisticsRequest
{
    /// <summary>
    /// The ID of the wireless gateway for which to get the data.
    /// </summary>
    public required string WirelessGatewayId { get; init; }
}
