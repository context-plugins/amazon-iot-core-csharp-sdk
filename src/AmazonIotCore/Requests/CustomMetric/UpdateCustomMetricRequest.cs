using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.CustomMetric;

/// <summary>
/// The inputs of the UpdateCustomMetric operation.
/// </summary>
public sealed record UpdateCustomMetricRequest
{
    /// <summary>
    /// The name of the custom metric. Cannot be updated.
    /// </summary>
    public required string MetricName { get; init; }

    public CustomMetricRequestUpdateCustomMetric? Body { get; init; }
}
