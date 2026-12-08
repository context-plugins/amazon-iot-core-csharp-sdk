using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.ThingRegistrationTasks;

/// <summary>
/// The inputs of the ListThingRegistrationTasks operation.
/// </summary>
public sealed record ListThingRegistrationTasksRequest
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The status of the bulk thing provisioning task.
    /// </summary>
    public StatusListThingRegistrationTasks? Status { get; init; }
}
