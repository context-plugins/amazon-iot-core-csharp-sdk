using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Data;

/// <summary>
/// The inputs of the DeleteQueuedMessages operation.
/// </summary>
public sealed record DeleteQueuedMessagesRequest
{
    /// <summary>
    /// The ID of a given wireless device for which downlink messages will be deleted.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// If message ID is "*", it cleares the entire downlink queue for a given device, specified by the wireless device ID. Otherwise, the downlink message with the specified message ID will be deleted.
    /// </summary>
    public required string MessageId { get; init; }

    /// <summary>
    /// The wireless device type, which can be either Sidewalk or LoRaWAN.
    /// </summary>
    public WirelessDeviceType? WirelessDeviceType { get; init; }
}
