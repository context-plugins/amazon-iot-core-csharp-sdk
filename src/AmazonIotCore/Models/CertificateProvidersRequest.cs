using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record CertificateProvidersRequest
{
    /// <summary>
    /// The ARN of the Lambda function that defines the authentication logic.
    /// </summary>
    [JsonPropertyName("lambdaFunctionArn")]
    public required string LambdaFunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of the operations that the certificate provider will use to generate certificates. Valid value: CreateCertificateFromCsr.
    /// </summary>
    [JsonPropertyName("accountDefaultForOperations")]
    public required IReadOnlyList<AccountDefaultForOperation> AccountDefaultForOperations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string that you can optionally pass in the CreateCertificateProvider request to make sure the request is idempotent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the certificate provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CertificateProvidersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LambdaFunctionArn.ValueEquals(other.LambdaFunctionArn)
            && AccountDefaultForOperations.ValueEquals(other.AccountDefaultForOperations)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LambdaFunctionArn);
        hash.AddValue(AccountDefaultForOperations);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
