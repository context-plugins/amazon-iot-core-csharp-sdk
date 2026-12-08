namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the CancelAuditTask operation.
/// </summary>
public sealed record CancelAuditTaskRequest
{
    /// <summary>
    /// The ID of the audit you want to cancel. You can only cancel an audit that is "IN_PROGRESS".
    /// </summary>
    public required string TaskId { get; init; }
}
