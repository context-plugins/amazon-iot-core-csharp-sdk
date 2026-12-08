using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record FleetMetricRequest
{
    /// <summary>
    /// The search query string.
    /// </summary>
    [JsonPropertyName("queryString")]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("aggregationType")]
    public required AggregationType AggregationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time in seconds between fleet metric emissions. Range [60(1 min), 86400(1 day)] and must be multiple of 60.
    /// </summary>
    [JsonPropertyName("period")]
    public required int Period { get; init; }

    /// <summary>
    /// The field to aggregate.
    /// </summary>
    [JsonPropertyName("aggregationField")]
    public required string AggregationField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fleet metric description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The query version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryVersion")]
    public string? QueryVersion { get; init; }

    /// <summary>
    /// The name of the index to search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// Used to support unit transformation such as milliseconds to seconds. The unit must be supported by CW metric. Default to null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public UnitFleetMetricRequest? Unit { get; init; }

    /// <summary>
    /// Metadata, which can be used to manage the fleet metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FleetMetricRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryString.ValueEquals(other.QueryString)
            && AggregationType.ValueEquals(other.AggregationType)
            && Period.ValueEquals(other.Period)
            && AggregationField.ValueEquals(other.AggregationField)
            && Description.ValueEquals(other.Description)
            && QueryVersion.ValueEquals(other.QueryVersion)
            && IndexName.ValueEquals(other.IndexName)
            && Unit.ValueEquals(other.Unit)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryString);
        hash.AddValue(AggregationType);
        hash.AddValue(Period);
        hash.AddValue(AggregationField);
        hash.AddValue(Description);
        hash.AddValue(QueryVersion);
        hash.AddValue(IndexName);
        hash.AddValue(Unit);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
