using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record StatusReason
{
    /// <summary>
    /// A code that provides additional context for the command execution status.
    /// </summary>
    [JsonPropertyName("reasonCode")]
    public required string ReasonCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A literal string for devices to optionally provide additional information about the reason code for a command execution status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasonDescription")]
    public string? ReasonDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
