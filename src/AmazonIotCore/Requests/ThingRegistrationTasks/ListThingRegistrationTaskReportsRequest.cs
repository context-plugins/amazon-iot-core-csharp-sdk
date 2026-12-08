using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.ThingRegistrationTasks;

/// <summary>
/// The inputs of the ListThingRegistrationTaskReports operation.
/// </summary>
public sealed record ListThingRegistrationTaskReportsRequest
{
    /// <summary>
    /// The id of the task.
    /// </summary>
    public required string TaskId { get; init; }

    /// <summary>
    /// The type of task report.
    /// </summary>
    public required ReportTypeListThingRegistrationTaskReports ReportType { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per request.
    /// </summary>
    public int? MaxResults { get; init; }
}
