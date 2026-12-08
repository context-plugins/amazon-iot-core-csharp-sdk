namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the GetPackageVersion operation.
/// </summary>
public sealed record GetPackageVersionRequest
{
    /// <summary>
    /// The name of the associated package.
    /// </summary>
    public required string PackageName { get; init; }

    /// <summary>
    /// The name of the target package version.
    /// </summary>
    public required string VersionName { get; init; }
}
