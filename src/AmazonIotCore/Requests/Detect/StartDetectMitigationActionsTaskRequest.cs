using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Detect;

/// <summary>
/// The inputs of the StartDetectMitigationActionsTask operation.
/// </summary>
public sealed record StartDetectMitigationActionsTaskRequest
{
    /// <summary>
    /// The unique identifier of the task.
    /// </summary>
    public required string TaskId { get; init; }

    public DetectMitigationactionsTasksRequest? Body { get; init; }
}
