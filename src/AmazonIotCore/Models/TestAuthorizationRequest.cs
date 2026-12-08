using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TestAuthorizationRequest
{
    /// <summary>
    /// The principal. Valid principals are CertificateArn (arn:aws:iot:region:accountId:cert/certificateId) and CognitoId (region:id).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principal")]
    public string? Principal { get; init; }

    /// <summary>
    /// The Cognito identity pool ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cognitoIdentityPoolId")]
    public string? CognitoIdentityPoolId { get; init; }

    /// <summary>
    /// A list of authorization info objects. Simulating authorization will create a response for each authInfo object in the list.
    /// </summary>
    [JsonPropertyName("authInfos")]
    public required IReadOnlyList<AuthInfo> AuthInfos
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When testing custom authorization, the policies specified here are treated as if they are attached to the principal being authorized.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyNamesToAdd")]
    public IReadOnlyList<string>? PolicyNamesToAdd { get; init; }

    /// <summary>
    /// When testing custom authorization, the policies specified here are treated as if they are not attached to the principal being authorized.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyNamesToSkip")]
    public IReadOnlyList<string>? PolicyNamesToSkip { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestAuthorizationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Principal.ValueEquals(other.Principal)
            && CognitoIdentityPoolId.ValueEquals(other.CognitoIdentityPoolId)
            && AuthInfos.ValueEquals(other.AuthInfos)
            && PolicyNamesToAdd.ValueEquals(other.PolicyNamesToAdd)
            && PolicyNamesToSkip.ValueEquals(other.PolicyNamesToSkip)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Principal);
        hash.AddValue(CognitoIdentityPoolId);
        hash.AddValue(AuthInfos);
        hash.AddValue(PolicyNamesToAdd);
        hash.AddValue(PolicyNamesToSkip);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
