using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GatewayListItem
{
    /// <summary>
    /// The ID of the wireless gateways that you want to add to the list of gateways when sending downlink messages.
    /// </summary>
    [JsonPropertyName("GatewayId")]
    public required string GatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The frequency to use for the gateways when sending a downlink message to the wireless device.
    /// </summary>
    [JsonPropertyName("DownlinkFrequency")]
    public required int DownlinkFrequency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
