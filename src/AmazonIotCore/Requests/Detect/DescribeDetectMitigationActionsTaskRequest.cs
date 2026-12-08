namespace AmazonIotCore.Requests.Detect;

/// <summary>
/// The inputs of the DescribeDetectMitigationActionsTask operation.
/// </summary>
public sealed record DescribeDetectMitigationActionsTaskRequest
{
    /// <summary>
    /// The unique identifier of the task.
    /// </summary>
    public required string TaskId { get; init; }
}
