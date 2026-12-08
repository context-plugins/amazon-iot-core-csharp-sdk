using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the ListAuditSuppressions operation.
/// </summary>
public sealed record ListAuditSuppressionsRequest
{
    public AuditSuppressionsListRequest? Body { get; init; }
}
