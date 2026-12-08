namespace AmazonIotCore.Requests.Detect;

/// <summary>
/// The inputs of the CancelDetectMitigationActionsTask operation.
/// </summary>
public sealed record CancelDetectMitigationActionsTaskRequest
{
    /// <summary>
    /// The unique identifier of the task.
    /// </summary>
    public required string TaskId { get; init; }
}
