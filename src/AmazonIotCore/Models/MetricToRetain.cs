using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record MetricToRetain
{
    /// <summary>
    /// What is measured by the behavior.
    /// </summary>
    [JsonPropertyName("metric")]
    public required string Metric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricDimension")]
    public MetricDimension? MetricDimension { get; init; }

    /// <summary>
    /// The value indicates exporting metrics related to the MetricToRetain when it's true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exportMetric")]
    public bool? ExportMetric { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
