using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DescribeCertificateProviderResponse
{
    /// <summary>
    /// The name of the certificate provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateProviderName")]
    public string? CertificateProviderName { get; init; }

    /// <summary>
    /// The ARN of the certificate provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateProviderArn")]
    public string? CertificateProviderArn { get; init; }

    /// <summary>
    /// The Lambda function ARN that's associated with the certificate provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionArn")]
    public string? LambdaFunctionArn { get; init; }

    /// <summary>
    /// A list of the operations that the certificate provider will use to generate certificates. Valid value: CreateCertificateFromCsr.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountDefaultForOperations")]
    public IReadOnlyList<AccountDefaultForOperation>? AccountDefaultForOperations { get; init; }

    /// <summary>
    /// The date-time string that indicates when the certificate provider was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date-time string that indicates when the certificate provider was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeCertificateProviderResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CertificateProviderName.ValueEquals(other.CertificateProviderName)
            && CertificateProviderArn.ValueEquals(other.CertificateProviderArn)
            && LambdaFunctionArn.ValueEquals(other.LambdaFunctionArn)
            && AccountDefaultForOperations.ValueEquals(other.AccountDefaultForOperations)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CertificateProviderName);
        hash.AddValue(CertificateProviderArn);
        hash.AddValue(LambdaFunctionArn);
        hash.AddValue(AccountDefaultForOperations);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
