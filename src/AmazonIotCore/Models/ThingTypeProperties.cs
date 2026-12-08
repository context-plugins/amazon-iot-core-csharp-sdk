using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingTypeProperties
{
    /// <summary>
    /// The description of the thing type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeDescription")]
    public string? ThingTypeDescription { get; init; }

    /// <summary>
    /// A list of searchable thing attribute names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchableAttributes")]
    public IReadOnlyList<string>? SearchableAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mqtt5Configuration")]
    public Mqtt5Configuration? Mqtt5Configuration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingTypeProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingTypeDescription.ValueEquals(other.ThingTypeDescription)
            && SearchableAttributes.ValueEquals(other.SearchableAttributes)
            && Mqtt5Configuration.ValueEquals(other.Mqtt5Configuration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingTypeDescription);
        hash.AddValue(SearchableAttributes);
        hash.AddValue(Mqtt5Configuration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
