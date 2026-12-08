using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LoRaWanDeviceMetadata
{
    /// <summary>
    /// The DevEUI value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DevEui")]
    public string? DevEui { get; init; }

    /// <summary>
    /// The FPort value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FPort")]
    public int? FPort { get; init; }

    /// <summary>
    /// The DataRate value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataRate")]
    public int? DataRate { get; init; }

    /// <summary>
    /// The device's channel frequency in Hz.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Frequency")]
    public int? Frequency { get; init; }

    /// <summary>
    /// The date and time of the metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public string? Timestamp { get; init; }

    /// <summary>
    /// Information about the gateways accessed by the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gateways")]
    public IReadOnlyList<LoRaWanGatewayMetadata>? Gateways { get; init; }

    /// <summary>
    /// Information about the LoRaWAN public network accessed by the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicGateways")]
    public IReadOnlyList<LoRaWanPublicGatewayMetadata>? PublicGateways { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LoRaWanDeviceMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DevEui.ValueEquals(other.DevEui)
            && FPort.ValueEquals(other.FPort)
            && DataRate.ValueEquals(other.DataRate)
            && Frequency.ValueEquals(other.Frequency)
            && Timestamp.ValueEquals(other.Timestamp)
            && Gateways.ValueEquals(other.Gateways)
            && PublicGateways.ValueEquals(other.PublicGateways)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DevEui);
        hash.AddValue(FPort);
        hash.AddValue(DataRate);
        hash.AddValue(Frequency);
        hash.AddValue(Timestamp);
        hash.AddValue(Gateways);
        hash.AddValue(PublicGateways);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
