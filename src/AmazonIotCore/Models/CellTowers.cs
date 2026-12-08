using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CellTowers
{
    /// <summary>
    /// GSM object information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gsm")]
    public IReadOnlyList<GsmObj>? Gsm { get; init; }

    /// <summary>
    /// WCDMA object information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wcdma")]
    public IReadOnlyList<WcdmaObj>? Wcdma { get; init; }

    /// <summary>
    /// TD-SCDMA object information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tdscdma")]
    public IReadOnlyList<TdscdmaObj>? Tdscdma { get; init; }

    /// <summary>
    /// LTE object information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lte")]
    public IReadOnlyList<LteObj>? Lte { get; init; }

    /// <summary>
    /// CDMA object information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cdma")]
    public IReadOnlyList<CdmaObj>? Cdma { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CellTowers? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Gsm.ValueEquals(other.Gsm)
            && Wcdma.ValueEquals(other.Wcdma)
            && Tdscdma.ValueEquals(other.Tdscdma)
            && Lte.ValueEquals(other.Lte)
            && Cdma.ValueEquals(other.Cdma)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Gsm);
        hash.AddValue(Wcdma);
        hash.AddValue(Tdscdma);
        hash.AddValue(Lte);
        hash.AddValue(Cdma);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
