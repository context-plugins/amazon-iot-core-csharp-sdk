using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.JobTemplates;

/// <summary>
/// The inputs of the CreateJobTemplate operation.
/// </summary>
public sealed record CreateJobTemplateRequest
{
    /// <summary>
    /// A unique identifier for the job template. We recommend using a UUID. Alpha-numeric characters, "-", and "_" are valid for use here.
    /// </summary>
    public required string JobTemplateId { get; init; }

    public JobTemplatesRequest? Body { get; init; }
}
