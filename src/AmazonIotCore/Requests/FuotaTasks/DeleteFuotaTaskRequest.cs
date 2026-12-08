namespace AmazonIotCore.Requests.FuotaTasks;

/// <summary>
/// The inputs of the DeleteFuotaTask operation.
/// </summary>
public sealed record DeleteFuotaTaskRequest
{
    public required string Id { get; init; }
}
