using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DeviceRegistrationStateEventConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sidewalk")]
    public SidewalkEventNotificationConfigurations? Sidewalk { get; init; }

    /// <summary>
    /// Denotes whether the wireless device ID device registration state event topic is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessDeviceIdEventTopic")]
    public WirelessDeviceIdEventTopic? WirelessDeviceIdEventTopic { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
