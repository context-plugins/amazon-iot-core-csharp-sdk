using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingDocument
{
    /// <summary>
    /// The thing name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The thing ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingId")]
    public string? ThingId { get; init; }

    /// <summary>
    /// The thing type name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeName")]
    public string? ThingTypeName { get; init; }

    /// <summary>
    /// Thing group and billing group names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupNames")]
    public IReadOnlyList<string>? ThingGroupNames { get; init; }

    /// <summary>
    /// The attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The unnamed shadow and named shadow. For more information about shadows, see IoT Device Shadow service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shadow")]
    public string? Shadow { get; init; }

    /// <summary>
    /// Contains Device Defender data. For more information about Device Defender, see Device Defender.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceDefender")]
    public string? DeviceDefender { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectivity")]
    public ThingConnectivity? Connectivity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThingName.ValueEquals(other.ThingName)
            && ThingId.ValueEquals(other.ThingId)
            && ThingTypeName.ValueEquals(other.ThingTypeName)
            && ThingGroupNames.ValueEquals(other.ThingGroupNames)
            && Attributes.ValueEquals(other.Attributes)
            && Shadow.ValueEquals(other.Shadow)
            && DeviceDefender.ValueEquals(other.DeviceDefender)
            && Connectivity.ValueEquals(other.Connectivity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThingName);
        hash.AddValue(ThingId);
        hash.AddValue(ThingTypeName);
        hash.AddValue(ThingGroupNames);
        hash.AddValue(Attributes);
        hash.AddValue(Shadow);
        hash.AddValue(DeviceDefender);
        hash.AddValue(Connectivity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
