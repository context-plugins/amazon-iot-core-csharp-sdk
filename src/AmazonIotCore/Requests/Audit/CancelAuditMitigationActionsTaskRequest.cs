namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the CancelAuditMitigationActionsTask operation.
/// </summary>
public sealed record CancelAuditMitigationActionsTaskRequest
{
    /// <summary>
    /// The unique identifier for the task that you want to cancel.
    /// </summary>
    public required string TaskId { get; init; }
}
