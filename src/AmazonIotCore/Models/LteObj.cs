using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LteObj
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
    /// E-UTRAN (Evolved Universal Terrestrial Radio Access Network) Cell Global Identifier.
    /// </summary>
    [JsonPropertyName("EutranCid")]
    public required int EutranCid { get; init; }

    /// <summary>
    /// LTE tracking area code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tac")]
    public int? Tac { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LteLocalId")]
    public LteLocalId? LteLocalId { get; init; }

    /// <summary>
    /// LTE timing advance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LteTimingAdvance")]
    public int? LteTimingAdvance { get; init; }

    /// <summary>
    /// Signal power of the reference signal received, measured in dBm (decibel-milliwatts).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rsrp")]
    public int? Rsrp { get; init; }

    /// <summary>
    /// Signal quality of the reference Signal received, measured in decibels (dB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rsrq")]
    public double? Rsrq { get; init; }

    /// <summary>
    /// Parameter that determines whether the LTE object is capable of supporting NR (new radio).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NrCapable")]
    public bool? NrCapable { get; init; }

    /// <summary>
    /// LTE object for network measurement reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LteNmr")]
    public IReadOnlyList<LteNmrObj>? LteNmr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LteObj? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mcc.ValueEquals(other.Mcc)
            && Mnc.ValueEquals(other.Mnc)
            && EutranCid.ValueEquals(other.EutranCid)
            && Tac.ValueEquals(other.Tac)
            && LteLocalId.ValueEquals(other.LteLocalId)
            && LteTimingAdvance.ValueEquals(other.LteTimingAdvance)
            && Rsrp.ValueEquals(other.Rsrp)
            && Rsrq.ValueEquals(other.Rsrq)
            && NrCapable.ValueEquals(other.NrCapable)
            && LteNmr.ValueEquals(other.LteNmr)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mcc);
        hash.AddValue(Mnc);
        hash.AddValue(EutranCid);
        hash.AddValue(Tac);
        hash.AddValue(LteLocalId);
        hash.AddValue(LteTimingAdvance);
        hash.AddValue(Rsrp);
        hash.AddValue(Rsrq);
        hash.AddValue(NrCapable);
        hash.AddValue(LteNmr);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
