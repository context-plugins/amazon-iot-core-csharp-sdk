using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.FuotaTasks;

/// <summary>
/// The inputs of the CreateFuotaTask operation.
/// </summary>
public sealed record CreateFuotaTaskRequest
{
    public FuotaTasksRequest? Body { get; init; }
}
