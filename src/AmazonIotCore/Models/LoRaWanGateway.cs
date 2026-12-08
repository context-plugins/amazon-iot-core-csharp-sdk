using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LoRaWanGateway
{
    /// <summary>
    /// The gateway's EUI value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayEui")]
    public string? GatewayEui { get; init; }

    /// <summary>
    /// The frequency band (RFRegion) value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RfRegion")]
    public string? RfRegion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JoinEuiFilters")]
    public IReadOnlyList<IReadOnlyList<string>>? JoinEuiFilters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetIdFilters")]
    public IReadOnlyList<string>? NetIdFilters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubBands")]
    public IReadOnlyList<int>? SubBands { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Beaconing")]
    public Beaconing? Beaconing { get; init; }

    /// <summary>
    /// The MaxEIRP value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxEirp")]
    public double? MaxEirp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LoRaWanGateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GatewayEui.ValueEquals(other.GatewayEui)
            && RfRegion.ValueEquals(other.RfRegion)
            && JoinEuiFilters.ValueEquals(other.JoinEuiFilters)
            && NetIdFilters.ValueEquals(other.NetIdFilters)
            && SubBands.ValueEquals(other.SubBands)
            && Beaconing.ValueEquals(other.Beaconing)
            && MaxEirp.ValueEquals(other.MaxEirp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GatewayEui);
        hash.AddValue(RfRegion);
        hash.AddValue(JoinEuiFilters);
        hash.AddValue(NetIdFilters);
        hash.AddValue(SubBands);
        hash.AddValue(Beaconing);
        hash.AddValue(MaxEirp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
