using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record AuthResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authInfo")]
    public AuthInfo? AuthInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowed")]
    public Allowed? Allowed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("denied")]
    public Denied? Denied { get; init; }

    /// <summary>
    /// The final authorization decision of this scenario. Multiple statements are taken into account when determining the authorization decision. An explicit deny statement can override multiple allow statements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authDecision")]
    public AuthDecision? AuthDecision { get; init; }

    /// <summary>
    /// Contains any missing context values found while evaluating policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingContextValues")]
    public IReadOnlyList<string>? MissingContextValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthInfo.ValueEquals(other.AuthInfo)
            && Allowed.ValueEquals(other.Allowed)
            && Denied.ValueEquals(other.Denied)
            && AuthDecision.ValueEquals(other.AuthDecision)
            && MissingContextValues.ValueEquals(other.MissingContextValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthInfo);
        hash.AddValue(Allowed);
        hash.AddValue(Denied);
        hash.AddValue(AuthDecision);
        hash.AddValue(MissingContextValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
