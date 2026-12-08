using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ConnectionStatusEventConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoRaWAN")]
    public LoRaWanConnectionStatusEventNotificationConfigurations? LoRaWan { get; init; }

    /// <summary>
    /// Denotes whether the wireless gateway ID connection status event topic is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewayIdEventTopic")]
    public WirelessGatewayIdEventTopic? WirelessGatewayIdEventTopic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
