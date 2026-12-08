using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record PositionEstimateRequest
{
    /// <summary>
    /// Retrieves an estimated device position by resolving WLAN measurement data. The position is resolved using HERE's Wi-Fi based solver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WiFiAccessPoints")]
    public IReadOnlyList<WiFiAccessPoint>? WiFiAccessPoints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CellTowers")]
    public CellTowers? CellTowers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ip")]
    public Ip? Ip { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gnss")]
    public Gnss? Gnss { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GnssMultiFrame")]
    public GnssMultiFrame? GnssMultiFrame { get; init; }

    /// <summary>
    /// Optional information that specifies the time when the position information will be resolved. It uses the Unix timestamp format. If not specified, the time at which the request was received will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedConfiguration")]
    public AdvancedConfiguration? AdvancedConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PositionEstimateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WiFiAccessPoints.ValueEquals(other.WiFiAccessPoints)
            && CellTowers.ValueEquals(other.CellTowers)
            && Ip.ValueEquals(other.Ip)
            && Gnss.ValueEquals(other.Gnss)
            && GnssMultiFrame.ValueEquals(other.GnssMultiFrame)
            && Timestamp.ValueEquals(other.Timestamp)
            && AdvancedConfiguration.ValueEquals(other.AdvancedConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WiFiAccessPoints);
        hash.AddValue(CellTowers);
        hash.AddValue(Ip);
        hash.AddValue(Gnss);
        hash.AddValue(GnssMultiFrame);
        hash.AddValue(Timestamp);
        hash.AddValue(AdvancedConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
