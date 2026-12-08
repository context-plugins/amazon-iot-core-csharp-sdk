using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingGroupMetadata
{
    /// <summary>
    /// The parent thing group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentGroupName")]
    public string? ParentGroupName { get; init; }

    /// <summary>
    /// The root parent thing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootToParentThingGroups")]
    public IReadOnlyList<GroupNameAndArn>? RootToParentThingGroups { get; init; }

    /// <summary>
    /// The UNIX timestamp of when the thing group was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingGroupMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParentGroupName.ValueEquals(other.ParentGroupName)
            && RootToParentThingGroups.ValueEquals(other.RootToParentThingGroups)
            && CreationDate.ValueEquals(other.CreationDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParentGroupName);
        hash.AddValue(RootToParentThingGroups);
        hash.AddValue(CreationDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
