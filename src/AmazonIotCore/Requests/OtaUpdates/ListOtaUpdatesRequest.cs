using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.OtaUpdates;

/// <summary>
/// The inputs of the ListOtaUpdates operation.
/// </summary>
public sealed record ListOtaUpdatesRequest
{
    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The OTA update job status.
    /// </summary>
    public OtaUpdateStatusListOtaUpdates? OtaUpdateStatus { get; init; }
}
