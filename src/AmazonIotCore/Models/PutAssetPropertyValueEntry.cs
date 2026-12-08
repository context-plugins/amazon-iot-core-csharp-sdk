using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record PutAssetPropertyValueEntry
{
    /// <summary>
    /// Optional. A unique identifier for this entry that you can define to better track which message caused an error in case of failure. Accepts substitution templates. Defaults to a new UUID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entryId")]
    public string? EntryId { get; init; }

    /// <summary>
    /// The ID of the IoT SiteWise asset. You must specify either a propertyAlias or both an aliasId and a propertyId. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The ID of the asset's property. You must specify either a propertyAlias or both an aliasId and a propertyId. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyId")]
    public string? PropertyId { get; init; }

    /// <summary>
    /// The name of the property alias associated with your asset property. You must specify either a propertyAlias or both an aliasId and a propertyId. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyAlias")]
    public string? PropertyAlias { get; init; }

    /// <summary>
    /// A list of property values to insert that each contain timestamp, quality, and value (TQV) information.
    /// </summary>
    [JsonPropertyName("propertyValues")]
    public required IReadOnlyList<AssetPropertyValue> PropertyValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutAssetPropertyValueEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntryId.ValueEquals(other.EntryId)
            && AssetId.ValueEquals(other.AssetId)
            && PropertyId.ValueEquals(other.PropertyId)
            && PropertyAlias.ValueEquals(other.PropertyAlias)
            && PropertyValues.ValueEquals(other.PropertyValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntryId);
        hash.AddValue(AssetId);
        hash.AddValue(PropertyId);
        hash.AddValue(PropertyAlias);
        hash.AddValue(PropertyValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
