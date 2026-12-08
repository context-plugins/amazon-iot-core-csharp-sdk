using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CloseTunnelRequest
{
    /// <summary>
    /// The ID of the tunnel to close.
    /// </summary>
    [JsonPropertyName("tunnelId")]
    public required string TunnelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When set to true, IoT Secure Tunneling deletes the tunnel data immediately.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delete")]
    public bool? Delete { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
