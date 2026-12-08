using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetMetrics operation.
/// </summary>
public sealed record GetMetricsRequest
{
    public MetricsRequest? Body { get; init; }
}
