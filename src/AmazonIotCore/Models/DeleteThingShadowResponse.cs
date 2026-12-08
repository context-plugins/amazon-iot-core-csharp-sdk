using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DeleteThingShadowResponse
{
    /// <summary>
    /// The state information, in JSON format.
    /// </summary>
    [JsonPropertyName("payload")]
    public required string Payload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
