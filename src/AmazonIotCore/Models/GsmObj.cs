using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GsmObj
{
    /// <summary>
    /// Mobile Country Code.
    /// </summary>
    [JsonPropertyName("Mcc")]
    public required int Mcc { get; init; }

    /// <summary>
    /// Mobile Network Code.
    /// </summary>
    [JsonPropertyName("Mnc")]
    public required int Mnc { get; init; }

    /// <summary>
    /// Location area code.
    /// </summary>
    [JsonPropertyName("Lac")]
    public required int Lac { get; init; }

    /// <summary>
    /// GERAN (GSM EDGE Radio Access Network) Cell Global Identifier.
    /// </summary>
    [JsonPropertyName("GeranCid")]
    public required int GeranCid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GsmLocalId")]
    public GsmLocalId? GsmLocalId { get; init; }

    /// <summary>
    /// Timing advance value, which corresponds to the length of time a signal takes to reach the base station from a mobile phone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GsmTimingAdvance")]
    public int? GsmTimingAdvance { get; init; }

    /// <summary>
    /// Rx level, which is the received signal power, measured in dBm (decibel-milliwatts).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RxLevel")]
    public int? RxLevel { get; init; }

    /// <summary>
    /// GSM object for network measurement reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GsmNmr")]
    public IReadOnlyList<GsmNmrObj>? GsmNmr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GsmObj? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mcc.ValueEquals(other.Mcc)
            && Mnc.ValueEquals(other.Mnc)
            && Lac.ValueEquals(other.Lac)
            && GeranCid.ValueEquals(other.GeranCid)
            && GsmLocalId.ValueEquals(other.GsmLocalId)
            && GsmTimingAdvance.ValueEquals(other.GsmTimingAdvance)
            && RxLevel.ValueEquals(other.RxLevel)
            && GsmNmr.ValueEquals(other.GsmNmr)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mcc);
        hash.AddValue(Mnc);
        hash.AddValue(Lac);
        hash.AddValue(GeranCid);
        hash.AddValue(GsmLocalId);
        hash.AddValue(GsmTimingAdvance);
        hash.AddValue(RxLevel);
        hash.AddValue(GsmNmr);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
