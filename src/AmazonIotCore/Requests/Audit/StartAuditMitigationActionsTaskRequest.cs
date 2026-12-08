using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the StartAuditMitigationActionsTask operation.
/// </summary>
public sealed record StartAuditMitigationActionsTaskRequest
{
    /// <summary>
    /// A unique identifier for the task. You can use this identifier to check the status of the task or to cancel it.
    /// </summary>
    public required string TaskId { get; init; }

    public AuditMitigationactionsTasksRequest? Body { get; init; }
}
