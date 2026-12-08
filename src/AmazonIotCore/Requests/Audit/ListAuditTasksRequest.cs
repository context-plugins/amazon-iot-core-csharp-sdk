using System;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the ListAuditTasks operation.
/// </summary>
public sealed record ListAuditTasksRequest
{
    /// <summary>
    /// The beginning of the time period. Audit information is retained for a limited time (90 days). Requesting a start time prior to what is retained results in an "InvalidRequestException".
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The end of the time period.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// A filter to limit the output to the specified type of audit: can be one of "ON_DEMAND_AUDIT_TASK" or "SCHEDULED__AUDIT_TASK".
    /// </summary>
    public TaskTypeListAuditTasks? TaskType { get; init; }

    /// <summary>
    /// A filter to limit the output to audits with the specified completion status: can be one of "IN_PROGRESS", "COMPLETED", "FAILED", or "CANCELED".
    /// </summary>
    public TaskStatusVariantCkopnp? TaskStatus { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time. The default is 25.
    /// </summary>
    public int? MaxResults { get; init; }
}
