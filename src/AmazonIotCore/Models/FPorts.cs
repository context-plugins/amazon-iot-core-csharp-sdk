using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record FPorts
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fuota")]
    public int? Fuota { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Multicast")]
    public int? Multicast { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClockSync")]
    public int? ClockSync { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public PositioningAwsIoTWirelessDevicesApi? Positioning { get; init; }

    /// <summary>
    /// Optional LoRaWAN application information, which can be used for geolocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Applications")]
    public IReadOnlyList<ApplicationConfig>? Applications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FPorts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Fuota.ValueEquals(other.Fuota)
            && Multicast.ValueEquals(other.Multicast)
            && ClockSync.ValueEquals(other.ClockSync)
            && Positioning.ValueEquals(other.Positioning)
            && Applications.ValueEquals(other.Applications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Fuota);
        hash.AddValue(Multicast);
        hash.AddValue(ClockSync);
        hash.AddValue(Positioning);
        hash.AddValue(Applications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
