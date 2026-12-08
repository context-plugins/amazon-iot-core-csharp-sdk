using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record HttpActionHeader
{
    /// <summary>
    /// The HTTP header key.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The HTTP header value. Substitution templates are supported.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
