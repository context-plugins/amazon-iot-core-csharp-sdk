using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DescribeTunnelRequest
{
    /// <summary>
    /// The tunnel to describe.
    /// </summary>
    [JsonPropertyName("tunnelId")]
    public required string TunnelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
