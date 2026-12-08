using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Jobs;

/// <summary>
/// The inputs of the StartNextPendingJobExecution operation.
/// </summary>
public sealed record StartNextPendingJobExecutionRequest
{
    /// <summary>
    /// The name of the thing associated with the device.
    /// </summary>
    public required string ThingName { get; init; }

    public ThingsJobsNextRequest? Body { get; init; }
}
