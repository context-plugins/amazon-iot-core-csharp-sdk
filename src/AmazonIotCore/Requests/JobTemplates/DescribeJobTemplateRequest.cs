namespace AmazonIotCore.Requests.JobTemplates;

/// <summary>
/// The inputs of the DescribeJobTemplate operation.
/// </summary>
public sealed record DescribeJobTemplateRequest
{
    /// <summary>
    /// The unique identifier of the job template.
    /// </summary>
    public required string JobTemplateId { get; init; }
}
