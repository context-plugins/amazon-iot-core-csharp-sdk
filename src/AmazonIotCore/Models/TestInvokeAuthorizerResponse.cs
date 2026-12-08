using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TestInvokeAuthorizerResponse
{
    /// <summary>
    /// True if the token is authenticated, otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAuthenticated")]
    public bool? IsAuthenticated { get; init; }

    /// <summary>
    /// The principal ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principalId")]
    public string? PrincipalId { get; init; }

    /// <summary>
    /// IAM policy documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyDocuments")]
    public IReadOnlyList<string>? PolicyDocuments { get; init; }

    /// <summary>
    /// The number of seconds after which the temporary credentials are refreshed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refreshAfterInSeconds")]
    public int? RefreshAfterInSeconds { get; init; }

    /// <summary>
    /// The number of seconds after which the connection is terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disconnectAfterInSeconds")]
    public int? DisconnectAfterInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestInvokeAuthorizerResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsAuthenticated.ValueEquals(other.IsAuthenticated)
            && PrincipalId.ValueEquals(other.PrincipalId)
            && PolicyDocuments.ValueEquals(other.PolicyDocuments)
            && RefreshAfterInSeconds.ValueEquals(other.RefreshAfterInSeconds)
            && DisconnectAfterInSeconds.ValueEquals(other.DisconnectAfterInSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsAuthenticated);
        hash.AddValue(PrincipalId);
        hash.AddValue(PolicyDocuments);
        hash.AddValue(RefreshAfterInSeconds);
        hash.AddValue(DisconnectAfterInSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
