using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SidewalkDevice
{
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
    /// The Sidewalk device private keys that will be used for onboarding the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateKeys")]
    public IReadOnlyList<CertificateList>? PrivateKeys { get; init; }

    /// <summary>
    /// The ID of the Sidewalk device profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceProfileId")]
    public string? DeviceProfileId { get; init; }

    /// <summary>
    /// The ID of the Sidewalk device profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateId")]
    public string? CertificateId { get; init; }

    /// <summary>
    /// The Sidewalk device status, such as provisioned or registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsIoTWirelessDevicesApi? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public SidewalkPositioning? Positioning { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SidewalkDevice? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AmazonId.ValueEquals(other.AmazonId)
            && SidewalkId.ValueEquals(other.SidewalkId)
            && SidewalkManufacturingSn.ValueEquals(other.SidewalkManufacturingSn)
            && DeviceCertificates.ValueEquals(other.DeviceCertificates)
            && PrivateKeys.ValueEquals(other.PrivateKeys)
            && DeviceProfileId.ValueEquals(other.DeviceProfileId)
            && CertificateId.ValueEquals(other.CertificateId)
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
        hash.AddValue(PrivateKeys);
        hash.AddValue(DeviceProfileId);
        hash.AddValue(CertificateId);
        hash.AddValue(Status);
        hash.AddValue(Positioning);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
