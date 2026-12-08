namespace AmazonIotCore.Requests.CustomMetric;

/// <summary>
/// The inputs of the DescribeCustomMetric operation.
/// </summary>
public sealed record DescribeCustomMetricRequest
{
    /// <summary>
    /// The name of the custom metric.
    /// </summary>
    public required string MetricName { get; init; }
}
