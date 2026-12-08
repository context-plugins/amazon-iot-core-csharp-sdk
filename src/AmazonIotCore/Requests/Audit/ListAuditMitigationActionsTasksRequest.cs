using System;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the ListAuditMitigationActionsTasks operation.
/// </summary>
public sealed record ListAuditMitigationActionsTasksRequest
{
    /// <summary>
    /// Specify this filter to limit results to tasks that began on or after a specific date and time.
    /// </summary>
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that were completed or canceled on or before a specific date and time.
    /// </summary>
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that were applied to results for a specific audit.
    /// </summary>
    public string? AuditTaskId { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that were applied to a specific audit finding.
    /// </summary>
    public string? FindingId { get; init; }

    /// <summary>
    /// Specify this filter to limit results to tasks that are in a specific state.
    /// </summary>
    public TaskStatusVariantCkopnp? TaskStatus { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time. The default is 25.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
