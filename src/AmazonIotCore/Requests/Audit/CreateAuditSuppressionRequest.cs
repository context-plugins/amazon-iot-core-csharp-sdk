using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the CreateAuditSuppression operation.
/// </summary>
public sealed record CreateAuditSuppressionRequest
{
    public AuditSuppressionsCreateRequest? Body { get; init; }
}
