using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record LoRaWanConnectionStatusEventNotificationConfigurations
{
    /// <summary>
    /// Denotes whether the gateway EUI connection status event topic is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayEuiEventTopic")]
    public GatewayEuiEventTopic? GatewayEuiEventTopic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
