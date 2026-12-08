namespace AmazonIotCore.Requests.FuotaTasks;

/// <summary>
/// The inputs of the GetFuotaTask operation.
/// </summary>
public sealed record GetFuotaTaskRequest
{
    public required string Id { get; init; }
}
