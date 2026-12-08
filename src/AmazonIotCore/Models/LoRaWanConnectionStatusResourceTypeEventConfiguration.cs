using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record LoRaWanConnectionStatusResourceTypeEventConfiguration
{
    /// <summary>
    /// Denotes whether the wireless gateway connection status event topic is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewayEventTopic")]
    public WirelessGatewayEventTopic? WirelessGatewayEventTopic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
