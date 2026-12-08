using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record RotateTunnelAccessTokenResponse
{
    /// <summary>
    /// The Amazon Resource Name for the tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tunnelArn")]
    public string? TunnelArn { get; init; }

    /// <summary>
    /// The client access token that the source local proxy uses to connect to IoT Secure Tunneling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceAccessToken")]
    public string? SourceAccessToken { get; init; }

    /// <summary>
    /// The client access token that the destination local proxy uses to connect to IoT Secure Tunneling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationAccessToken")]
    public string? DestinationAccessToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
