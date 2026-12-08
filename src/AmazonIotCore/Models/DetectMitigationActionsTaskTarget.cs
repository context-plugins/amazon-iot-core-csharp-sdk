using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DetectMitigationActionsTaskTarget
{
    /// <summary>
    /// The unique identifiers of the violations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationIds")]
    public IReadOnlyList<string>? ViolationIds { get; init; }

    /// <summary>
    /// The name of the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileName")]
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The name of the behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behaviorName")]
    public string? BehaviorName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectMitigationActionsTaskTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ViolationIds.ValueEquals(other.ViolationIds)
            && SecurityProfileName.ValueEquals(other.SecurityProfileName)
            && BehaviorName.ValueEquals(other.BehaviorName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ViolationIds);
        hash.AddValue(SecurityProfileName);
        hash.AddValue(BehaviorName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
