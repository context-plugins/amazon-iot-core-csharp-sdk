using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record CertificateProvidersRequestUpdateCertificateProvider
{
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CertificateProvidersRequestUpdateCertificateProvider? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LambdaFunctionArn.ValueEquals(other.LambdaFunctionArn)
            && AccountDefaultForOperations.ValueEquals(other.AccountDefaultForOperations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LambdaFunctionArn);
        hash.AddValue(AccountDefaultForOperations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
