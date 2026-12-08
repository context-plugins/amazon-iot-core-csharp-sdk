using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DescribeAuditSuppression operation.
/// </summary>
public sealed record DescribeAuditSuppressionRequest
{
    public AuditSuppressionsDescribeRequest? Body { get; init; }
}
