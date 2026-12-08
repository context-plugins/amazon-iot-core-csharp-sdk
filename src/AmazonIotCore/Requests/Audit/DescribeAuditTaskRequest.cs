namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DescribeAuditTask operation.
/// </summary>
public sealed record DescribeAuditTaskRequest
{
    /// <summary>
    /// The ID of the audit whose information you want to get.
    /// </summary>
    public required string TaskId { get; init; }
}
