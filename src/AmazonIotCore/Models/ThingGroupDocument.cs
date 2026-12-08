using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingGroupDocument
{
    /// <summary>
    /// The thing group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupName")]
    public string? ThingGroupName { get; init; }

    /// <summary>
    /// The thing group ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupId")]
    public string? ThingGroupId { get; init; }

    /// <summary>
    /// The thing group description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupDescription")]
    public string? ThingGroupDescription { get; init; }

    /// <summary>
    /// The thing group attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Parent group names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentGroupNames")]
    public IReadOnlyList<string>? ParentGroupNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingGroupDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingGroupName.ValueEquals(other.ThingGroupName)
            && ThingGroupId.ValueEquals(other.ThingGroupId)
            && ThingGroupDescription.ValueEquals(other.ThingGroupDescription)
            && Attributes.ValueEquals(other.Attributes)
            && ParentGroupNames.ValueEquals(other.ParentGroupNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingGroupName);
        hash.AddValue(ThingGroupId);
        hash.AddValue(ThingGroupDescription);
        hash.AddValue(Attributes);
        hash.AddValue(ParentGroupNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
