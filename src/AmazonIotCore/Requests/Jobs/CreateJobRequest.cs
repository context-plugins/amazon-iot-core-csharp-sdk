using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Jobs;

/// <summary>
/// The inputs of the CreateJob operation.
/// </summary>
public sealed record CreateJobRequest
{
    /// <summary>
    /// A job identifier which must be unique for your account. We recommend using a UUID. Alpha-numeric characters, "-" and "_" are valid for use here.
    /// </summary>
    public required string JobId { get; init; }

    public JobsRequest? Body { get; init; }
}
