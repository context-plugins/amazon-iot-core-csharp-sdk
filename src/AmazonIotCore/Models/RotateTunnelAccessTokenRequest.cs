using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record RotateTunnelAccessTokenRequest
{
    /// <summary>
    /// The tunnel for which you want to rotate the access tokens.
    /// </summary>
    [JsonPropertyName("tunnelId")]
    public required string TunnelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The mode of the client that will use the client token, which can be either the source or destination, or both source and destination.
    /// </summary>
    [JsonPropertyName("clientMode")]
    public required ClientMode ClientMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConfig")]
    public DestinationConfig? DestinationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
