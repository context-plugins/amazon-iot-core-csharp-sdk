using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Jobs;

/// <summary>
/// The inputs of the CancelJob operation.
/// </summary>
public sealed record CancelJobRequest
{
    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// (Optional) If true job executions with status "IN_PROGRESS" and "QUEUED" are canceled, otherwise only job executions with status "QUEUED" are canceled. The default is false. Canceling a job which is "IN_PROGRESS", will cause a device which is executing the job to be unable to update the job execution status. Use caution and ensure that each device executing a job which is canceled is able to recover to a valid state.
    /// </summary>
    public bool? Force { get; init; }

    public JobsCancelRequest? Body { get; init; }
}
