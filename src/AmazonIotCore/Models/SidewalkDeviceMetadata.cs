using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SidewalkDeviceMetadata
{
    /// <summary>
    /// The RSSI value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rssi")]
    public int? Rssi { get; init; }

    /// <summary>
    /// Sidewalk device battery level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BatteryLevel")]
    public BatteryLevel? BatteryLevel { get; init; }

    /// <summary>
    /// Sidewalk device status notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Event")]
    public EventAwsIoTOperationsApi? Event { get; init; }

    /// <summary>
    /// Device state defines the device status of sidewalk device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceState")]
    public DeviceState? DeviceState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
