using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SidewalkGetDeviceProfile
{
    /// <summary>
    /// The Sidewalk application server public key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationServerPublicKey")]
    public string? ApplicationServerPublicKey { get; init; }

    /// <summary>
    /// Gets information about the certification status of a Sidewalk device profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QualificationStatus")]
    public bool? QualificationStatus { get; init; }

    /// <summary>
    /// The DAK certificate information of the Sidewalk device profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DakCertificateMetadata")]
    public IReadOnlyList<DakCertificateMetadata>? DakCertificateMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SidewalkGetDeviceProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationServerPublicKey.ValueEquals(other.ApplicationServerPublicKey)
            && QualificationStatus.ValueEquals(other.QualificationStatus)
            && DakCertificateMetadata.ValueEquals(other.DakCertificateMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationServerPublicKey);
        hash.AddValue(QualificationStatus);
        hash.AddValue(DakCertificateMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
