using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the ListSbomValidationResults operation.
/// </summary>
public sealed record ListSbomValidationResultsRequest
{
    /// <summary>
    /// The name of the new software package.
    /// </summary>
    public required string PackageName { get; init; }

    /// <summary>
    /// The name of the new package version.
    /// </summary>
    public required string VersionName { get; init; }

    /// <summary>
    /// The end result of the
    /// </summary>
    public ValidationResultListSbomValidationResults? ValidationResult { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token that can be used to retrieve the next set of results, or null if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
