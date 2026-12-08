namespace AmazonIotCore.Requests.CustomMetric;

/// <summary>
/// The inputs of the DeleteCustomMetric operation.
/// </summary>
public sealed record DeleteCustomMetricRequest
{
    /// <summary>
    /// The name of the custom metric.
    /// </summary>
    public required string MetricName { get; init; }
}
