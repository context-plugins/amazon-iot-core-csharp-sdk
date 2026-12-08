using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ThingIndexingConfiguration
{
    /// <summary>
    /// Thing indexing mode. Valid values are: REGISTRY – Your thing index contains registry data only. REGISTRY_AND_SHADOW - Your thing index contains registry and shadow data. OFF - Thing indexing is disabled.
    /// </summary>
    [JsonPropertyName("thingIndexingMode")]
    public required ThingIndexingMode ThingIndexingMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Thing connectivity indexing mode. Valid values are: STATUS – Your thing index contains connectivity status. To enable thing connectivity indexing, thingIndexMode must not be set to OFF. OFF - Thing connectivity status indexing is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingConnectivityIndexingMode")]
    public ThingConnectivityIndexingMode? ThingConnectivityIndexingMode { get; init; }

    /// <summary>
    /// Device Defender indexing mode. Valid values are: VIOLATIONS – Your thing index contains Device Defender violations. To enable Device Defender indexing, deviceDefenderIndexingMode must not be set to OFF. OFF - Device Defender indexing is disabled. For more information about Device Defender violations, see Device Defender Detect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceDefenderIndexingMode")]
    public DeviceDefenderIndexingMode? DeviceDefenderIndexingMode { get; init; }

    /// <summary>
    /// Named shadow indexing mode. Valid values are: ON – Your thing index contains named shadow. To enable thing named shadow indexing, namedShadowIndexingMode must not be set to OFF. OFF - Named shadow indexing is disabled. For more information about Shadows, see IoT Device Shadow service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namedShadowIndexingMode")]
    public NamedShadowIndexingMode? NamedShadowIndexingMode { get; init; }

    /// <summary>
    /// Contains fields that are indexed and whose types are already known by the Fleet Indexing service. This is an optional field. For more information, see Managed fields in the Amazon Web Services IoT Core Developer Guide. You can't modify managed fields by updating fleet indexing configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedFields")]
    public IReadOnlyList<Field>? ManagedFields { get; init; }

    /// <summary>
    /// Contains custom field names and their data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyList<Field>? CustomFields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public IndexingFilter? Filter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingIndexingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingIndexingMode.ValueEquals(other.ThingIndexingMode)
            && ThingConnectivityIndexingMode.ValueEquals(other.ThingConnectivityIndexingMode)
            && DeviceDefenderIndexingMode.ValueEquals(other.DeviceDefenderIndexingMode)
            && NamedShadowIndexingMode.ValueEquals(other.NamedShadowIndexingMode)
            && ManagedFields.ValueEquals(other.ManagedFields)
            && CustomFields.ValueEquals(other.CustomFields)
            && Filter.ValueEquals(other.Filter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingIndexingMode);
        hash.AddValue(ThingConnectivityIndexingMode);
        hash.AddValue(DeviceDefenderIndexingMode);
        hash.AddValue(NamedShadowIndexingMode);
        hash.AddValue(ManagedFields);
        hash.AddValue(CustomFields);
        hash.AddValue(Filter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
