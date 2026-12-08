using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record WirelessDeviceImportTaskAwsIoTWirelessDeviceImportTaskApi
{
    /// <summary>
    /// The ID of the wireless device import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the wireless device import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the Sidewalk destination that that describes the IoT rule to route messages from the device in the import task that will be onboarded to AWS IoT Wireless
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationName")]
    public string? DestinationName { get; init; }

    /// <summary>
    /// The integration status of the Device Location feature for Sidewalk devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public PositioningVariantOidcsr? Positioning { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sidewalk")]
    public SidewalkGetStartImportInfo? Sidewalk { get; init; }

    /// <summary>
    /// The time at which the import task was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The status information of the wireless device import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusWirelessDeviceImportTask? Status { get; init; }

    /// <summary>
    /// The reason that provides additional information about the import task status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The summary information of count of wireless devices that are waiting for the control log to be added to an import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitializedImportedDeviceCount")]
    public int? InitializedImportedDeviceCount { get; init; }

    /// <summary>
    /// The summary information of count of wireless devices in an import task that are waiting in the queue to be onboarded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingImportedDeviceCount")]
    public int? PendingImportedDeviceCount { get; init; }

    /// <summary>
    /// The summary information of count of wireless devices in an import task that have been onboarded to the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnboardedImportedDeviceCount")]
    public int? OnboardedImportedDeviceCount { get; init; }

    /// <summary>
    /// The summary information of count of wireless devices in an import task that failed to onboarded to the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedImportedDeviceCount")]
    public int? FailedImportedDeviceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
