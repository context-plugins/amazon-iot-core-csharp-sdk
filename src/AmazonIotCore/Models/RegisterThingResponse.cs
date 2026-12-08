using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record RegisterThingResponse
{
    /// <summary>
    /// The certificate data, in PEM format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificatePem")]
    public string? CertificatePem { get; init; }

    /// <summary>
    /// ARNs for the generated resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArns")]
    public IReadOnlyDictionary<string, string>? ResourceArns
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegisterThingResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CertificatePem.ValueEquals(other.CertificatePem)
            && ResourceArns.ValueEquals(other.ResourceArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CertificatePem);
        hash.AddValue(ResourceArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
