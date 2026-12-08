using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.FuotaTasks;

/// <summary>
/// The inputs of the UpdateFuotaTask operation.
/// </summary>
public sealed record UpdateFuotaTaskRequest
{
    public required string Id { get; init; }

    public FuotaTasksRequestUpdateFuotaTask? Body { get; init; }
}
