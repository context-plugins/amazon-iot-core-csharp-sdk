using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Jobs;

/// <summary>
/// The inputs of the UpdateJobExecution operation.
/// </summary>
public sealed record UpdateJobExecutionRequest
{
    /// <summary>
    /// The unique identifier assigned to this job when it was created.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The name of the thing associated with the device.
    /// </summary>
    public required string ThingName { get; init; }

    public ThingsJobsRequest? Body { get; init; }
}
