namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the DescribeJobExecution2 operation.
/// </summary>
public sealed record DescribeJobExecution2Request
{
    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The name of the thing on which the job execution is running.
    /// </summary>
    public required string ThingName { get; init; }

    /// <summary>
    /// A string (consisting of the digits "0" through "9" which is used to specify a particular job execution on a particular device.
    /// </summary>
    public int? ExecutionNumber { get; init; }
}
