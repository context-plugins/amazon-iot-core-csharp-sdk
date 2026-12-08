namespace AmazonIotCore.Requests.FleetMetric;

/// <summary>
/// The inputs of the DescribeFleetMetric operation.
/// </summary>
public sealed record DescribeFleetMetricRequest
{
    /// <summary>
    /// The name of the fleet metric to describe.
    /// </summary>
    public required string MetricName { get; init; }
}
