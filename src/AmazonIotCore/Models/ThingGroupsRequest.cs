using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingGroupsRequest
{
    /// <summary>
    /// The name of the parent thing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentGroupName")]
    public string? ParentGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupProperties")]
    public ThingGroupProperties? ThingGroupProperties { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the thing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingGroupsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParentGroupName.ValueEquals(other.ParentGroupName)
            && ThingGroupProperties.ValueEquals(other.ThingGroupProperties)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParentGroupName);
        hash.AddValue(ThingGroupProperties);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
