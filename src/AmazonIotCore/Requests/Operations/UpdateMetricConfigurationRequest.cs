using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the UpdateMetricConfiguration operation.
/// </summary>
public sealed record UpdateMetricConfigurationRequest
{
    public GetMetricConfigurationResponse? Body { get; init; }
}
