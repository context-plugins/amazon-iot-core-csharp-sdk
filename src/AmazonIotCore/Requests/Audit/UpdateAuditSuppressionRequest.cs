using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the UpdateAuditSuppression operation.
/// </summary>
public sealed record UpdateAuditSuppressionRequest
{
    public AuditSuppression? Body { get; init; }
}
