namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the DeletePackageVersion operation.
/// </summary>
public sealed record DeletePackageVersionRequest
{
    /// <summary>
    /// The name of the associated software package.
    /// </summary>
    public required string PackageName { get; init; }

    /// <summary>
    /// The name of the target package version.
    /// </summary>
    public required string VersionName { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }
}
