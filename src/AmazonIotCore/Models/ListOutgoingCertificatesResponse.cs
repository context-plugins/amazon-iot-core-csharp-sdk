using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ListOutgoingCertificatesResponse
{
    /// <summary>
    /// The certificates that are being transferred but not yet accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outgoingCertificates")]
    public IReadOnlyList<OutgoingCertificate>? OutgoingCertificates { get; init; }

    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextMarker")]
    public string? NextMarker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListOutgoingCertificatesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutgoingCertificates.ValueEquals(other.OutgoingCertificates)
            && NextMarker.ValueEquals(other.NextMarker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutgoingCertificates);
        hash.AddValue(NextMarker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
