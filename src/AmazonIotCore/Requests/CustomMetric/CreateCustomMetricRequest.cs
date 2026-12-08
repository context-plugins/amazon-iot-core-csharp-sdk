using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.CustomMetric;

/// <summary>
/// The inputs of the CreateCustomMetric operation.
/// </summary>
public sealed record CreateCustomMetricRequest
{
    /// <summary>
    /// The name of the custom metric. This will be used in the metric report submitted from the device/thing. The name can't begin with aws:. You can't change the name after you define it.
    /// </summary>
    public required string MetricName { get; init; }

    public CustomMetricRequest? Body { get; init; }
}
