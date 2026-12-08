namespace AmazonIotCore.Requests.Jobs;

/// <summary>
/// The inputs of the DescribeJob operation.
/// </summary>
public sealed record DescribeJobRequest
{
    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// Provides a view of the job document before and after the substitution parameters have been resolved with their exact values.
    /// </summary>
    public bool? BeforeSubstitution { get; init; }
}
