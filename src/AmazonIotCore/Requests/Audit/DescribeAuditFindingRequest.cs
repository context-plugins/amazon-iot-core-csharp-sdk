namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DescribeAuditFinding operation.
/// </summary>
public sealed record DescribeAuditFindingRequest
{
    /// <summary>
    /// A unique identifier for a single audit finding. You can use this identifier to apply mitigation actions to the finding.
    /// </summary>
    public required string FindingId { get; init; }
}
