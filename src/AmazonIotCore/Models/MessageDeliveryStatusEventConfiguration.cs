using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record MessageDeliveryStatusEventConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sidewalk")]
    public SidewalkEventNotificationConfigurations? Sidewalk { get; init; }

    /// <summary>
    /// Denotes whether the wireless device ID message delivery status event topic is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessDeviceIdEventTopic")]
    public WirelessDeviceIdEventTopicMessageDeliveryStatusEventConfiguration? WirelessDeviceIdEventTopic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
