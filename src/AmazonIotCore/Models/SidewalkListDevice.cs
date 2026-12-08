using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SidewalkListDevice
{
    /// <summary>
    /// The Sidewalk Amazon ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonId")]
    public string? AmazonId { get; init; }

    /// <summary>
    /// The sidewalk device identification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SidewalkId")]
    public string? SidewalkId { get; init; }

    /// <summary>
    /// The Sidewalk manufacturing series number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SidewalkManufacturingSn")]
    public string? SidewalkManufacturingSn { get; init; }

    /// <summary>
    /// The sidewalk device certificates for Ed25519 and P256r1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceCertificates")]
    public IReadOnlyList<CertificateList>? DeviceCertificates { get; init; }

    /// <summary>
    /// Sidewalk object used by list functions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceProfileId")]
    public string? DeviceProfileId { get; init; }

    /// <summary>
    /// The status of the Sidewalk devices, such as provisioned or registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusSidewalkListDevice? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public SidewalkPositioning? Positioning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SidewalkListDevice? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AmazonId.ValueEquals(other.AmazonId)
            && SidewalkId.ValueEquals(other.SidewalkId)
            && SidewalkManufacturingSn.ValueEquals(other.SidewalkManufacturingSn)
            && DeviceCertificates.ValueEquals(other.DeviceCertificates)
            && DeviceProfileId.ValueEquals(other.DeviceProfileId)
            && Status.ValueEquals(other.Status)
            && Positioning.ValueEquals(other.Positioning)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AmazonId);
        hash.AddValue(SidewalkId);
        hash.AddValue(SidewalkManufacturingSn);
        hash.AddValue(DeviceCertificates);
        hash.AddValue(DeviceProfileId);
        hash.AddValue(Status);
        hash.AddValue(Positioning);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
