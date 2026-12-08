using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ImportedSidewalkDevice
{
    /// <summary>
    /// The Sidewalk manufacturing serial number (SMSN) of the Sidewalk device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SidewalkManufacturingSn")]
    public string? SidewalkManufacturingSn { get; init; }

    /// <summary>
    /// The onboarding status of the Sidewalk device in the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnboardingStatus")]
    public OnboardingStatus? OnboardingStatus { get; init; }

    /// <summary>
    /// The reason for the onboarding status information for the Sidewalk device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnboardingStatusReason")]
    public string? OnboardingStatusReason { get; init; }

    /// <summary>
    /// The time at which the status information was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTime")]
    public DateTimeOffset? LastUpdateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
