using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.FleetMetric;

/// <summary>
/// The inputs of the CreateFleetMetric operation.
/// </summary>
public sealed record CreateFleetMetricRequest
{
    /// <summary>
    /// The name of the fleet metric to create.
    /// </summary>
    public required string MetricName { get; init; }

    public FleetMetricRequest? Body { get; init; }
}
