namespace AmazonIotCore.Requests.Packages;

/// <summary>
/// The inputs of the GetPackage operation.
/// </summary>
public sealed record GetPackageRequest
{
    /// <summary>
    /// The name of the target software package.
    /// </summary>
    public required string PackageName { get; init; }
}
