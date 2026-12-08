using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ThingGroupIndexingConfiguration
{
    /// <summary>
    /// Thing group indexing mode.
    /// </summary>
    [JsonPropertyName("thingGroupIndexingMode")]
    public required ThingGroupIndexingMode ThingGroupIndexingMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contains fields that are indexed and whose types are already known by the Fleet Indexing service. This is an optional field. For more information, see Managed fields in the Amazon Web Services IoT Core Developer Guide. You can't modify managed fields by updating fleet indexing configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedFields")]
    public IReadOnlyList<Field>? ManagedFields { get; init; }

    /// <summary>
    /// A list of thing group fields to index. This list cannot contain any managed fields. Use the GetIndexingConfiguration API to get a list of managed fields. Contains custom field names and their data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyList<Field>? CustomFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingGroupIndexingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingGroupIndexingMode.ValueEquals(other.ThingGroupIndexingMode)
            && ManagedFields.ValueEquals(other.ManagedFields)
            && CustomFields.ValueEquals(other.CustomFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingGroupIndexingMode);
        hash.AddValue(ManagedFields);
        hash.AddValue(CustomFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
