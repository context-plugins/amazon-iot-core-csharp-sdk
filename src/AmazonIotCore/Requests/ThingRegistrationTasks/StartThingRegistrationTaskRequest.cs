using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ThingRegistrationTasks;

/// <summary>
/// The inputs of the StartThingRegistrationTask operation.
/// </summary>
public sealed record StartThingRegistrationTaskRequest
{
    public ThingRegistrationTasksRequest? Body { get; init; }
}
