using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the ListPackageVersions operation.
/// </summary>
public sealed record ListPackageVersionsRequest
{
    /// <summary>
    /// The name of the target software package.
    /// </summary>
    public required string PackageName { get; init; }

    /// <summary>
    /// The status of the package version. For more information, see Package version lifecycle.
    /// </summary>
    public StatusListPackageVersions? Status { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
