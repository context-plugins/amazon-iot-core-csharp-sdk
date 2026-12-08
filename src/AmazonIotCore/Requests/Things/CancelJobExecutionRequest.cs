using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the CancelJobExecution operation.
/// </summary>
public sealed record CancelJobExecutionRequest
{
    /// <summary>
    /// The ID of the job to be canceled.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The name of the thing whose execution of the job will be canceled.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// (Optional) If true the job execution will be canceled if it has status IN_PROGRESS or QUEUED, otherwise the job execution will be canceled only if it has status QUEUED. If you attempt to cancel a job execution that is IN_PROGRESS, and you do not set force to true, then an InvalidStateTransitionException will be thrown. The default is false. Canceling a job execution which is "IN_PROGRESS", will cause the device to be unable to update the job execution status. Use caution and ensure that the device is able to recover to a valid state.
    /// </summary>
    public bool? Force { get; init; }

    public ThingsJobsCancelRequest? Body { get; init; }
}
