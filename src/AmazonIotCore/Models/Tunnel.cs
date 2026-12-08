using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record Tunnel
{
    /// <summary>
    /// A unique alpha-numeric ID that identifies a tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tunnelId")]
    public string? TunnelId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of a tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tunnelArn")]
    public string? TunnelArn { get; init; }

    /// <summary>
    /// The status of a tunnel. Valid values are: Open and Closed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusOpen? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceConnectionState")]
    public ConnectionState? SourceConnectionState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConnectionState")]
    public ConnectionState? DestinationConnectionState { get; init; }

    /// <summary>
    /// A description of the tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConfig")]
    public DestinationConfig? DestinationConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutConfig")]
    public ApiTunnelingIotTimeoutConfig? TimeoutConfig { get; init; }

    /// <summary>
    /// A list of tag metadata associated with the secure tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<ApiTunnelingIotTag>? Tags { get; init; }

    /// <summary>
    /// The time when the tunnel was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The last time the tunnel was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Tunnel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TunnelId.ValueEquals(other.TunnelId)
            && TunnelArn.ValueEquals(other.TunnelArn)
            && Status.ValueEquals(other.Status)
            && SourceConnectionState.ValueEquals(other.SourceConnectionState)
            && DestinationConnectionState.ValueEquals(other.DestinationConnectionState)
            && Description.ValueEquals(other.Description)
            && DestinationConfig.ValueEquals(other.DestinationConfig)
            && TimeoutConfig.ValueEquals(other.TimeoutConfig)
            && Tags.ValueEquals(other.Tags)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TunnelId);
        hash.AddValue(TunnelArn);
        hash.AddValue(Status);
        hash.AddValue(SourceConnectionState);
        hash.AddValue(DestinationConnectionState);
        hash.AddValue(Description);
        hash.AddValue(DestinationConfig);
        hash.AddValue(TimeoutConfig);
        hash.AddValue(Tags);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
