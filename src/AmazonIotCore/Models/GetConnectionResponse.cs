using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GetConnectionResponse
{
    /// <summary>
    /// The connection state of the client. Returns true if the client is currently connected, or false if the client is not connected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connected")]
    public bool? Connected { get; init; }

    /// <summary>
    /// The name of the thing associated with the principal of the MQTT client, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// Indicates whether the client is using a clean session. Returns true for clean sessions or false for persistent sessions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cleanSession")]
    public bool? CleanSession { get; init; }

    /// <summary>
    /// The IP address of the client that initiated the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceIp")]
    public string? SourceIp { get; init; }

    /// <summary>
    /// The client's source port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourcePort")]
    public int? SourcePort { get; init; }

    /// <summary>
    /// The IP address of the Amazon Web Services IoT Core endpoint that the client connected to. For clients connected to VPC endpoints, this is the private IP address of the network interface the client is connected to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetIp")]
    public string? TargetIp { get; init; }

    /// <summary>
    /// The port number of the Amazon Web Services IoT Core endpoint that the client connected to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetPort")]
    public int? TargetPort { get; init; }

    /// <summary>
    /// The keep-alive interval in seconds that the client specified when establishing the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keepAliveDuration")]
    public int? KeepAliveDuration { get; init; }

    /// <summary>
    /// Unix timestamp (in milliseconds) indicating when the client connected. Present only when connected is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectedSince")]
    public int? ConnectedSince { get; init; }

    /// <summary>
    /// Unix timestamp (in milliseconds) indicating when the client disconnected. Present only when connected is false. This information is available for 30 minutes after the client disconnects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disconnectedSince")]
    public int? DisconnectedSince { get; init; }

    /// <summary>
    /// The reason for the last disconnection, if the client is currently disconnected. See the developer guide for valid disconnect reasons.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disconnectReason")]
    public string? DisconnectReason { get; init; }

    /// <summary>
    /// The session expiry interval in seconds for the MQTT client connection. This is configured by the user. This value indicates how long the session will remain active after the client disconnects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionExpiry")]
    public int? SessionExpiry { get; init; }

    /// <summary>
    /// The unique identifier of the MQTT client. This is the same client ID that was used when the client established the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint. Present for clients connected to IoT Core via a VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
