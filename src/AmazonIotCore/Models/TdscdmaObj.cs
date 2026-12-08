using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TdscdmaObj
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
    /// Location Area Code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lac")]
    public int? Lac { get; init; }

    /// <summary>
    /// UTRAN (UMTS Terrestrial Radio Access Network) Cell Global Identifier.
    /// </summary>
    [JsonPropertyName("UtranCid")]
    public required int UtranCid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TdscdmaLocalId")]
    public TdscdmaLocalId? TdscdmaLocalId { get; init; }

    /// <summary>
    /// TD-SCDMA Timing advance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TdscdmaTimingAdvance")]
    public int? TdscdmaTimingAdvance { get; init; }

    /// <summary>
    /// Signal power of the received signal (Received Signal Code Power), measured in decibel-milliwatts (dBm).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rscp")]
    public int? Rscp { get; init; }

    /// <summary>
    /// Path loss, or path attenuation, is the reduction in power density of an electromagnetic wave as it propagates through space.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PathLoss")]
    public int? PathLoss { get; init; }

    /// <summary>
    /// TD-SCDMA object for network measurement reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TdscdmaNmr")]
    public IReadOnlyList<TdscdmaNmrObj>? TdscdmaNmr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TdscdmaObj? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mcc.ValueEquals(other.Mcc)
            && Mnc.ValueEquals(other.Mnc)
            && Lac.ValueEquals(other.Lac)
            && UtranCid.ValueEquals(other.UtranCid)
            && TdscdmaLocalId.ValueEquals(other.TdscdmaLocalId)
            && TdscdmaTimingAdvance.ValueEquals(other.TdscdmaTimingAdvance)
            && Rscp.ValueEquals(other.Rscp)
            && PathLoss.ValueEquals(other.PathLoss)
            && TdscdmaNmr.ValueEquals(other.TdscdmaNmr)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mcc);
        hash.AddValue(Mnc);
        hash.AddValue(Lac);
        hash.AddValue(UtranCid);
        hash.AddValue(TdscdmaLocalId);
        hash.AddValue(TdscdmaTimingAdvance);
        hash.AddValue(Rscp);
        hash.AddValue(PathLoss);
        hash.AddValue(TdscdmaNmr);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
