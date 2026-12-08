using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WcdmaObj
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
    [JsonPropertyName("WcdmaLocalId")]
    public WcdmaLocalId? WcdmaLocalId { get; init; }

    /// <summary>
    /// Received Signal Code Power (signal power) (dBm).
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
    /// WCDMA object for network measurement reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WcdmaNmr")]
    public IReadOnlyList<WcdmaNmrObj>? WcdmaNmr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WcdmaObj? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mcc.ValueEquals(other.Mcc)
            && Mnc.ValueEquals(other.Mnc)
            && Lac.ValueEquals(other.Lac)
            && UtranCid.ValueEquals(other.UtranCid)
            && WcdmaLocalId.ValueEquals(other.WcdmaLocalId)
            && Rscp.ValueEquals(other.Rscp)
            && PathLoss.ValueEquals(other.PathLoss)
            && WcdmaNmr.ValueEquals(other.WcdmaNmr)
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
        hash.AddValue(WcdmaLocalId);
        hash.AddValue(Rscp);
        hash.AddValue(PathLoss);
        hash.AddValue(WcdmaNmr);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
