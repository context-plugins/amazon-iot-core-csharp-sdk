using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AssetPropertyValue
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("value")]
    public required AssetPropertyVariant Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("timestamp")]
    public required AssetPropertyTimestamp Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional. A string that describes the quality of the value. Accepts substitution templates. Must be GOOD, BAD, or UNCERTAIN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quality")]
    public string? Quality { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
