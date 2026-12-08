namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DeleteScheduledAudit operation.
/// </summary>
public sealed record DeleteScheduledAuditRequest
{
    /// <summary>
    /// The name of the scheduled audit you want to delete.
    /// </summary>
    public required string ScheduledAuditName { get; init; }
}
