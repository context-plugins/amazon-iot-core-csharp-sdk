using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingConnectivity
{
    /// <summary>
    /// True if the thing is connected to the Amazon Web Services IoT Core service; false if it is not connected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connected")]
    public bool? Connected { get; init; }

    /// <summary>
    /// The epoch time (in milliseconds) when the thing last connected or disconnected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public int? Timestamp { get; init; }

    /// <summary>
    /// The reason that the client is disconnected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disconnectReason")]
    public string? DisconnectReason { get; init; }

    /// <summary>
    /// The keep-alive interval in seconds that the client specified when establishing the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keepAliveDuration")]
    public int? KeepAliveDuration { get; init; }

    /// <summary>
    /// Indicates whether the client is using a clean session. Returns true for clean sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cleanSession")]
    public bool? CleanSession { get; init; }

    /// <summary>
    /// The session expiry interval in seconds for the MQTT client connection. This value indicates how long the session will remain active after the client disconnects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionExpiry")]
    public int? SessionExpiry { get; init; }

    /// <summary>
    /// The unique identifier of the MQTT client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
