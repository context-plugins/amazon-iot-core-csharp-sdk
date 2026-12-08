namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DescribeAuditMitigationActionsTask operation.
/// </summary>
public sealed record DescribeAuditMitigationActionsTaskRequest
{
    /// <summary>
    /// The unique identifier for the audit mitigation task.
    /// </summary>
    public required string TaskId { get; init; }
}
