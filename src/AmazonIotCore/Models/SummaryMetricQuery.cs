using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SummaryMetricQuery
{
    /// <summary>
    /// The id of the summary metric query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryId")]
    public string? QueryId { get; init; }

    /// <summary>
    /// The name of the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public MetricNameSummaryMetricQuery? MetricName { get; init; }

    /// <summary>
    /// The dimensions of the summary metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<Dimension>? Dimensions { get; init; }

    /// <summary>
    /// The aggregation period of the summary metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AggregationPeriod")]
    public AggregationPeriodSummaryMetricQuery? AggregationPeriod { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SummaryMetricQuery? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryId.ValueEquals(other.QueryId)
            && MetricName.ValueEquals(other.MetricName)
            && Dimensions.ValueEquals(other.Dimensions)
            && AggregationPeriod.ValueEquals(other.AggregationPeriod)
            && StartTimestamp.ValueEquals(other.StartTimestamp)
            && EndTimestamp.ValueEquals(other.EndTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryId);
        hash.AddValue(MetricName);
        hash.AddValue(Dimensions);
        hash.AddValue(AggregationPeriod);
        hash.AddValue(StartTimestamp);
        hash.AddValue(EndTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
