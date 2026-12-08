using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the UpdateScheduledAudit operation.
/// </summary>
public sealed record UpdateScheduledAuditRequest
{
    /// <summary>
    /// The name of the scheduled audit. (Max. 128 chars)
    /// </summary>
    public required string ScheduledAuditName { get; init; }

    public AuditScheduledauditsRequestUpdateScheduledAudit? Body { get; init; }
}
