using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the ListAuditFindings operation.
/// </summary>
public sealed record ListAuditFindingsRequest
{
    public AuditFindingsRequest? Body { get; init; }
}
