using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CdmaObj
{
    /// <summary>
    /// CDMA system ID (SID).
    /// </summary>
    [JsonPropertyName("SystemId")]
    public required int SystemId { get; init; }

    /// <summary>
    /// CDMA network ID (NID).
    /// </summary>
    [JsonPropertyName("NetworkId")]
    public required int NetworkId { get; init; }

    /// <summary>
    /// CDMA base station ID (BSID).
    /// </summary>
    [JsonPropertyName("BaseStationId")]
    public required int BaseStationId { get; init; }

    /// <summary>
    /// CDMA registration zone (RZ).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegistrationZone")]
    public int? RegistrationZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdmaLocalId")]
    public CdmaLocalId? CdmaLocalId { get; init; }

    /// <summary>
    /// Transmit power level of the pilot signal, measured in dBm (decibel-milliwatts).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PilotPower")]
    public int? PilotPower { get; init; }

    /// <summary>
    /// CDMA base station latitude in degrees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseLat")]
    public double? BaseLat { get; init; }

    /// <summary>
    /// CDMA base station longitude in degrees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseLng")]
    public double? BaseLng { get; init; }

    /// <summary>
    /// CDMA network measurement reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdmaNmr")]
    public IReadOnlyList<CdmaNmrObj>? CdmaNmr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CdmaObj? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SystemId.ValueEquals(other.SystemId)
            && NetworkId.ValueEquals(other.NetworkId)
            && BaseStationId.ValueEquals(other.BaseStationId)
            && RegistrationZone.ValueEquals(other.RegistrationZone)
            && CdmaLocalId.ValueEquals(other.CdmaLocalId)
            && PilotPower.ValueEquals(other.PilotPower)
            && BaseLat.ValueEquals(other.BaseLat)
            && BaseLng.ValueEquals(other.BaseLng)
            && CdmaNmr.ValueEquals(other.CdmaNmr)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SystemId);
        hash.AddValue(NetworkId);
        hash.AddValue(BaseStationId);
        hash.AddValue(RegistrationZone);
        hash.AddValue(CdmaLocalId);
        hash.AddValue(PilotPower);
        hash.AddValue(BaseLat);
        hash.AddValue(BaseLng);
        hash.AddValue(CdmaNmr);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
