using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record LoRaWanJoinEventNotificationConfigurations
{
    /// <summary>
    /// Denotes whether the Dev EUI join event topic is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DevEuiEventTopic")]
    public DevEuiEventTopic? DevEuiEventTopic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
