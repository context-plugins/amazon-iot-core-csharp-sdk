using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingAttribute
{
    /// <summary>
    /// The name of the thing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The name of the thing type, if the thing has been associated with a type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeName")]
    public string? ThingTypeName { get; init; }

    /// <summary>
    /// The thing ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingArn")]
    public string? ThingArn { get; init; }

    /// <summary>
    /// A list of thing attributes which are name-value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The version of the thing record in the registry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingAttribute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingName.ValueEquals(other.ThingName)
            && ThingTypeName.ValueEquals(other.ThingTypeName)
            && ThingArn.ValueEquals(other.ThingArn)
            && Attributes.ValueEquals(other.Attributes)
            && Version.ValueEquals(other.Version)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingName);
        hash.AddValue(ThingTypeName);
        hash.AddValue(ThingArn);
        hash.AddValue(Attributes);
        hash.AddValue(Version);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
