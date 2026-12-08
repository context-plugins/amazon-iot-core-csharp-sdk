using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the CreateScheduledAudit operation.
/// </summary>
public sealed record CreateScheduledAuditRequest
{
    /// <summary>
    /// The name you want to give to the scheduled audit. (Max. 128 chars)
    /// </summary>
    public required string ScheduledAuditName { get; init; }

    public AuditScheduledauditsRequest? Body { get; init; }
}
