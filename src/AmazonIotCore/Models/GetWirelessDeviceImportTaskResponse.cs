using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetWirelessDeviceImportTaskResponse
{
    /// <summary>
    /// The identifier of the import task for which information is retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the destination that's assigned to the wireless devices in the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationName")]
    public string? DestinationName { get; init; }

    /// <summary>
    /// The integration status of the Device Location feature for LoRaWAN and Sidewalk devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public PositioningAwsIoTWirelessDeviceImportTaskApi? Positioning { get; init; }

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
    /// The import task status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsIoTWirelessDeviceImportTaskApi? Status { get; init; }

    /// <summary>
    /// The reason for the provided status information, such as a validation error that causes the import task to fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The number of devices in the import task that are waiting for the control log to start processing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitializedImportedDeviceCount")]
    public int? InitializedImportedDeviceCount { get; init; }

    /// <summary>
    /// The number of devices in the import task that are waiting in the import task queue to be onboarded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingImportedDeviceCount")]
    public int? PendingImportedDeviceCount { get; init; }

    /// <summary>
    /// The number of devices in the import task that have been onboarded to the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnboardedImportedDeviceCount")]
    public int? OnboardedImportedDeviceCount { get; init; }

    /// <summary>
    /// The number of devices in the import task that failed to onboard to the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedImportedDeviceCount")]
    public int? FailedImportedDeviceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
