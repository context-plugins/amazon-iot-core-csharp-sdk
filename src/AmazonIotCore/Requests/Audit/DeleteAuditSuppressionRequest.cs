using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DeleteAuditSuppression operation.
/// </summary>
public sealed record DeleteAuditSuppressionRequest
{
    public AuditSuppressionsDeleteRequest? Body { get; init; }
}
