namespace AmazonIotCore.Requests.ThingRegistrationTasks;

/// <summary>
/// The inputs of the DescribeThingRegistrationTask operation.
/// </summary>
public sealed record DescribeThingRegistrationTaskRequest
{
    /// <summary>
    /// The task ID.
    /// </summary>
    public required string TaskId { get; init; }
}
