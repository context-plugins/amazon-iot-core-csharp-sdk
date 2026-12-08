using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record OpenTunnelResponse
{
    /// <summary>
    /// A unique alpha-numeric tunnel ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tunnelId")]
    public string? TunnelId { get; init; }

    /// <summary>
    /// The Amazon Resource Name for the tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tunnelArn")]
    public string? TunnelArn { get; init; }

    /// <summary>
    /// The access token the source local proxy uses to connect to IoT Secure Tunneling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceAccessToken")]
    public string? SourceAccessToken { get; init; }

    /// <summary>
    /// The access token the destination local proxy uses to connect to IoT Secure Tunneling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationAccessToken")]
    public string? DestinationAccessToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
