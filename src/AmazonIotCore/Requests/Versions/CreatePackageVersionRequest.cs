using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the CreatePackageVersion operation.
/// </summary>
public sealed record CreatePackageVersionRequest
{
    /// <summary>
    /// The name of the associated software package.
    /// </summary>
    public required string PackageName { get; init; }

    /// <summary>
    /// The name of the new package version.
    /// </summary>
    public required string VersionName { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }

    public PackagesVersionsRequest? Body { get; init; }
}
