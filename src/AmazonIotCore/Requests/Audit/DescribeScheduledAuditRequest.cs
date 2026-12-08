namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DescribeScheduledAudit operation.
/// </summary>
public sealed record DescribeScheduledAuditRequest
{
    /// <summary>
    /// The name of the scheduled audit whose information you want to get.
    /// </summary>
    public required string ScheduledAuditName { get; init; }
}
