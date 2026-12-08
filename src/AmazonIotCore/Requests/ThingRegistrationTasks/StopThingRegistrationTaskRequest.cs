namespace AmazonIotCore.Requests.ThingRegistrationTasks;

/// <summary>
/// The inputs of the StopThingRegistrationTask operation.
/// </summary>
public sealed record StopThingRegistrationTaskRequest
{
    /// <summary>
    /// The bulk thing provisioning task ID.
    /// </summary>
    public required string TaskId { get; init; }
}
