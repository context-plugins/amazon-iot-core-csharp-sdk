using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LoRaWanDeviceProfile
{
    /// <summary>
    /// The SupportsClassB value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsClassB")]
    public bool? SupportsClassB { get; init; }

    /// <summary>
    /// The ClassBTimeout value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassBTimeout")]
    public int? ClassBTimeout { get; init; }

    /// <summary>
    /// The PingSlotPeriod value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PingSlotPeriod")]
    public int? PingSlotPeriod { get; init; }

    /// <summary>
    /// The PingSlotDR value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PingSlotDr")]
    public int? PingSlotDr { get; init; }

    /// <summary>
    /// The PingSlotFreq value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PingSlotFreq")]
    public int? PingSlotFreq { get; init; }

    /// <summary>
    /// The SupportsClassC value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsClassC")]
    public bool? SupportsClassC { get; init; }

    /// <summary>
    /// The ClassCTimeout value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassCTimeout")]
    public int? ClassCTimeout { get; init; }

    /// <summary>
    /// The MAC version (such as OTAA 1.1 or OTAA 1.0.3) to use with this device profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacVersion")]
    public string? MacVersion { get; init; }

    /// <summary>
    /// The version of regional parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegParamsRevision")]
    public string? RegParamsRevision { get; init; }

    /// <summary>
    /// The RXDelay1 value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RxDelay1")]
    public int? RxDelay1 { get; init; }

    /// <summary>
    /// The RXDROffset1 value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RxDrOffset1")]
    public int? RxDrOffset1 { get; init; }

    /// <summary>
    /// The RXDataRate2 value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RxDataRate2")]
    public int? RxDataRate2 { get; init; }

    /// <summary>
    /// The RXFreq2 value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RxFreq2")]
    public int? RxFreq2 { get; init; }

    /// <summary>
    /// The list of values that make up the FactoryPresetFreqs value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FactoryPresetFreqsList")]
    public IReadOnlyList<int>? FactoryPresetFreqsList { get; init; }

    /// <summary>
    /// The MaxEIRP value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxEirp")]
    public int? MaxEirp { get; init; }

    /// <summary>
    /// The MaxDutyCycle value. It ranges from 0 to 15.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxDutyCycle")]
    public int? MaxDutyCycle { get; init; }

    /// <summary>
    /// The frequency band (RFRegion) value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RfRegion")]
    public string? RfRegion { get; init; }

    /// <summary>
    /// The SupportsJoin value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsJoin")]
    public bool? SupportsJoin { get; init; }

    /// <summary>
    /// The Supports32BitFCnt value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Supports32BitFCnt")]
    public bool? Supports32BitFCnt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LoRaWanDeviceProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SupportsClassB.ValueEquals(other.SupportsClassB)
            && ClassBTimeout.ValueEquals(other.ClassBTimeout)
            && PingSlotPeriod.ValueEquals(other.PingSlotPeriod)
            && PingSlotDr.ValueEquals(other.PingSlotDr)
            && PingSlotFreq.ValueEquals(other.PingSlotFreq)
            && SupportsClassC.ValueEquals(other.SupportsClassC)
            && ClassCTimeout.ValueEquals(other.ClassCTimeout)
            && MacVersion.ValueEquals(other.MacVersion)
            && RegParamsRevision.ValueEquals(other.RegParamsRevision)
            && RxDelay1.ValueEquals(other.RxDelay1)
            && RxDrOffset1.ValueEquals(other.RxDrOffset1)
            && RxDataRate2.ValueEquals(other.RxDataRate2)
            && RxFreq2.ValueEquals(other.RxFreq2)
            && FactoryPresetFreqsList.ValueEquals(other.FactoryPresetFreqsList)
            && MaxEirp.ValueEquals(other.MaxEirp)
            && MaxDutyCycle.ValueEquals(other.MaxDutyCycle)
            && RfRegion.ValueEquals(other.RfRegion)
            && SupportsJoin.ValueEquals(other.SupportsJoin)
            && Supports32BitFCnt.ValueEquals(other.Supports32BitFCnt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SupportsClassB);
        hash.AddValue(ClassBTimeout);
        hash.AddValue(PingSlotPeriod);
        hash.AddValue(PingSlotDr);
        hash.AddValue(PingSlotFreq);
        hash.AddValue(SupportsClassC);
        hash.AddValue(ClassCTimeout);
        hash.AddValue(MacVersion);
        hash.AddValue(RegParamsRevision);
        hash.AddValue(RxDelay1);
        hash.AddValue(RxDrOffset1);
        hash.AddValue(RxDataRate2);
        hash.AddValue(RxFreq2);
        hash.AddValue(FactoryPresetFreqsList);
        hash.AddValue(MaxEirp);
        hash.AddValue(MaxDutyCycle);
        hash.AddValue(RfRegion);
        hash.AddValue(SupportsJoin);
        hash.AddValue(Supports32BitFCnt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
