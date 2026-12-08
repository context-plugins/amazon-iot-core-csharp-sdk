using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Data;

/// <summary>
/// The inputs of the ListQueuedMessages operation.
/// </summary>
public sealed record ListQueuedMessagesRequest
{
    /// <summary>
    /// The ID of a given wireless device which the downlink message packets are being sent.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The wireless device type, whic can be either Sidewalk or LoRaWAN.
    /// </summary>
    public WirelessDeviceType? WirelessDeviceType { get; init; }
}
