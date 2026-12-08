using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ListSecurityProfilesResponse
{
    /// <summary>
    /// A list of security profile identifiers (names and ARNs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileIdentifiers")]
    public IReadOnlyList<SecurityProfileIdentifier>? SecurityProfileIdentifiers { get; init; }

    /// <summary>
    /// A token that can be used to retrieve the next set of results, or null if there are no additional results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListSecurityProfilesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfileIdentifiers.ValueEquals(other.SecurityProfileIdentifiers)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfileIdentifiers);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
