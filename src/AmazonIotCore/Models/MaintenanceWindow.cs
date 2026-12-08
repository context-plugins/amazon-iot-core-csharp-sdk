using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record MaintenanceWindow
{
    /// <summary>
    /// Displays the start time of the next maintenance window.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Displays the duration of the next maintenance window.
    /// </summary>
    [JsonPropertyName("durationInMinutes")]
    public required int DurationInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
