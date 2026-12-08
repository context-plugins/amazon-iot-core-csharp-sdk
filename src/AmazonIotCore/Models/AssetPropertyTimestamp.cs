using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AssetPropertyTimestamp
{
    /// <summary>
    /// A string that contains the time in seconds since epoch. Accepts substitution templates.
    /// </summary>
    [JsonPropertyName("timeInSeconds")]
    public required string TimeInSeconds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional. A string that contains the nanosecond time offset. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offsetInNanos")]
    public string? OffsetInNanos { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
