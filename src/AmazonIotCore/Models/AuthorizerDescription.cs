using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record AuthorizerDescription
{
    /// <summary>
    /// The authorizer name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerName")]
    public string? AuthorizerName { get; init; }

    /// <summary>
    /// The authorizer ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerArn")]
    public string? AuthorizerArn { get; init; }

    /// <summary>
    /// The authorizer's Lambda function ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerFunctionArn")]
    public string? AuthorizerFunctionArn { get; init; }

    /// <summary>
    /// The key used to extract the token from the HTTP headers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenKeyName")]
    public string? TokenKeyName { get; init; }

    /// <summary>
    /// The public keys used to validate the token signature returned by your custom authentication service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenSigningPublicKeys")]
    public IReadOnlyDictionary<string, string>? TokenSigningPublicKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the authorizer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsIoTAuthorizerApi? Status { get; init; }

    /// <summary>
    /// The UNIX timestamp of when the authorizer was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The UNIX timestamp of when the authorizer was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// Specifies whether IoT validates the token signature in an authorization request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signingDisabled")]
    public bool? SigningDisabled { get; init; }

    /// <summary>
    /// When true, the result from the authorizer’s Lambda function is cached for the time specified in refreshAfterInSeconds. The cached result is used while the device reuses the same HTTP connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableCachingForHttp")]
    public bool? EnableCachingForHttp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorizerDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizerName.ValueEquals(other.AuthorizerName)
            && AuthorizerArn.ValueEquals(other.AuthorizerArn)
            && AuthorizerFunctionArn.ValueEquals(other.AuthorizerFunctionArn)
            && TokenKeyName.ValueEquals(other.TokenKeyName)
            && TokenSigningPublicKeys.ValueEquals(other.TokenSigningPublicKeys)
            && Status.ValueEquals(other.Status)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && SigningDisabled.ValueEquals(other.SigningDisabled)
            && EnableCachingForHttp.ValueEquals(other.EnableCachingForHttp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizerName);
        hash.AddValue(AuthorizerArn);
        hash.AddValue(AuthorizerFunctionArn);
        hash.AddValue(TokenKeyName);
        hash.AddValue(TokenSigningPublicKeys);
        hash.AddValue(Status);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(SigningDisabled);
        hash.AddValue(EnableCachingForHttp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
