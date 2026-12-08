using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.FuotaTasks;

/// <summary>
/// The inputs of the StartFuotaTask operation.
/// </summary>
public sealed record StartFuotaTaskRequest
{
    public required string Id { get; init; }

    public FuotaTasksRequestStartFuotaTask? Body { get; init; }
}
