using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CloudwatchMetricAction
{
    /// <summary>
    /// The IAM role that allows access to the CloudWatch metric.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CloudWatch metric namespace name.
    /// </summary>
    [JsonPropertyName("metricNamespace")]
    public required string MetricNamespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CloudWatch metric name.
    /// </summary>
    [JsonPropertyName("metricName")]
    public required string MetricName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CloudWatch metric value.
    /// </summary>
    [JsonPropertyName("metricValue")]
    public required string MetricValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The metric unit supported by CloudWatch.
    /// </summary>
    [JsonPropertyName("metricUnit")]
    public required string MetricUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional Unix timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricTimestamp")]
    public string? MetricTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
