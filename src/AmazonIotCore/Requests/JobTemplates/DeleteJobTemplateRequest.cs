namespace AmazonIotCore.Requests.JobTemplates;

/// <summary>
/// The inputs of the DeleteJobTemplate operation.
/// </summary>
public sealed record DeleteJobTemplateRequest
{
    /// <summary>
    /// The unique identifier of the job template to delete.
    /// </summary>
    public required string JobTemplateId { get; init; }
}
