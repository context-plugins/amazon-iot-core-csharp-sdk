using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DefaultAuthorizerRequest
{
    /// <summary>
    /// The authorizer name.
    /// </summary>
    [JsonPropertyName("authorizerName")]
    public required string AuthorizerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
