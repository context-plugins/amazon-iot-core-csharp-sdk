namespace AmazonIotCore.Requests.FleetMetric;

/// <summary>
/// The inputs of the DeleteFleetMetric operation.
/// </summary>
public sealed record DeleteFleetMetricRequest
{
    /// <summary>
    /// The name of the fleet metric to delete.
    /// </summary>
    public required string MetricName { get; init; }

    /// <summary>
    /// The expected version of the fleet metric to delete.
    /// </summary>
    public int? ExpectedVersion { get; init; }
}
