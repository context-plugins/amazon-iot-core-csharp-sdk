using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the ListJobExecutionsForJob2 operation.
/// </summary>
public sealed record ListJobExecutionsForJob2Request
{
    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The status of the job.
    /// </summary>
    public StatusVariantKeydvk? Status { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
