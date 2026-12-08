using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.FleetMetric;

/// <summary>
/// The inputs of the UpdateFleetMetric operation.
/// </summary>
public sealed record UpdateFleetMetricRequest
{
    /// <summary>
    /// The name of the fleet metric to update.
    /// </summary>
    public required string MetricName { get; init; }

    public FleetMetricRequestUpdateFleetMetric? Body { get; init; }
}
