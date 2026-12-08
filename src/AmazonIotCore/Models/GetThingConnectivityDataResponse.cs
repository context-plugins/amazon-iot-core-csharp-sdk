using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetThingConnectivityDataResponse
{
    /// <summary>
    /// The name of your IoT thing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// A Boolean that indicates the connectivity status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connected")]
    public bool? Connected { get; init; }

    /// <summary>
    /// The timestamp of when the device connected or disconnected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The reason that the client is disconnected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disconnectReason")]
    public DisconnectReason? DisconnectReason { get; init; }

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
    /// The IP address of the Amazon Web Services IoT Core endpoint that the client connected to.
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
    /// The ID of the VPC endpoint. Present for clients connected to Amazon Web Services IoT Core via a VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcEndpointId")]
    public string? VpcEndpointId { get; init; }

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
