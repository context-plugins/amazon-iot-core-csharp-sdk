using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record AuthorizerRequest
{
    /// <summary>
    /// The ARN of the authorizer's Lambda function.
    /// </summary>
    [JsonPropertyName("authorizerFunctionArn")]
    public required string AuthorizerFunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the token key used to extract the token from the HTTP headers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenKeyName")]
    public string? TokenKeyName { get; init; }

    /// <summary>
    /// The public keys used to verify the digital signature returned by your custom authentication service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenSigningPublicKeys")]
    public IReadOnlyDictionary<string, string>? TokenSigningPublicKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the create authorizer request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAuthorizerRequest? Status { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the custom authorizer. For URI Request parameters use format: ...key1=value1&amp;key2=value2... For the CLI command-line parameter use format: &amp;&amp;tags "key1=value1&amp;key2=value2..." For the cli-input-json file use format: "tags": "key1=value1&amp;key2=value2..."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Specifies whether IoT validates the token signature in an authorization request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signingDisabled")]
    public bool? SigningDisabled { get; init; }

    /// <summary>
    /// When true, the result from the authorizer’s Lambda function is cached for clients that use persistent HTTP connections. The results are cached for the time specified by the Lambda function in refreshAfterInSeconds. This value does not affect authorization of clients that use MQTT connections. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableCachingForHttp")]
    public bool? EnableCachingForHttp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorizerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizerFunctionArn.ValueEquals(other.AuthorizerFunctionArn)
            && TokenKeyName.ValueEquals(other.TokenKeyName)
            && TokenSigningPublicKeys.ValueEquals(other.TokenSigningPublicKeys)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && SigningDisabled.ValueEquals(other.SigningDisabled)
            && EnableCachingForHttp.ValueEquals(other.EnableCachingForHttp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizerFunctionArn);
        hash.AddValue(TokenKeyName);
        hash.AddValue(TokenSigningPublicKeys);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(SigningDisabled);
        hash.AddValue(EnableCachingForHttp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
