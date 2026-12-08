using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SummaryMetricQueryResult
{
    /// <summary>
    /// The ID of the summary metric results query operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryId")]
    public string? QueryId { get; init; }

    /// <summary>
    /// The status of the summary metric query result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStatus")]
    public QueryStatus? QueryStatus { get; init; }

    /// <summary>
    /// The error message for the summary metric query result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Error")]
    public string? Error { get; init; }

    /// <summary>
    /// The name of the summary metric query result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public MetricName? MetricName { get; init; }

    /// <summary>
    /// The dimensions of the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<Dimension>? Dimensions { get; init; }

    /// <summary>
    /// The aggregation period of the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AggregationPeriod")]
    public AggregationPeriod? AggregationPeriod { get; init; }

    /// <summary>
    /// The start timestamp for the summary metric query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTimestamp")]
    public DateTimeOffset? StartTimestamp { get; init; }

    /// <summary>
    /// The end timestamp for the summary metric query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTimestamp")]
    public DateTimeOffset? EndTimestamp { get; init; }

    /// <summary>
    /// The timestamp of each aggregation result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamps")]
    public IReadOnlyList<DateTimeOffset>? Timestamps { get; init; }

    /// <summary>
    /// The list of aggregated summary metric query results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Values")]
    public IReadOnlyList<MetricQueryValue>? Values { get; init; }

    /// <summary>
    /// The units of measurement to be used for interpreting the aggregation result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public string? Unit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SummaryMetricQueryResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryId.ValueEquals(other.QueryId)
            && QueryStatus.ValueEquals(other.QueryStatus)
            && Error.ValueEquals(other.Error)
            && MetricName.ValueEquals(other.MetricName)
            && Dimensions.ValueEquals(other.Dimensions)
            && AggregationPeriod.ValueEquals(other.AggregationPeriod)
            && StartTimestamp.ValueEquals(other.StartTimestamp)
            && EndTimestamp.ValueEquals(other.EndTimestamp)
            && Timestamps.ValueEquals(other.Timestamps)
            && Values.ValueEquals(other.Values)
            && Unit.ValueEquals(other.Unit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryId);
        hash.AddValue(QueryStatus);
        hash.AddValue(Error);
        hash.AddValue(MetricName);
        hash.AddValue(Dimensions);
        hash.AddValue(AggregationPeriod);
        hash.AddValue(StartTimestamp);
        hash.AddValue(EndTimestamp);
        hash.AddValue(Timestamps);
        hash.AddValue(Values);
        hash.AddValue(Unit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
