using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Packages;

/// <summary>
/// The inputs of the UpdatePackage operation.
/// </summary>
public sealed record UpdatePackageRequest
{
    /// <summary>
    /// The name of the target software package.
    /// </summary>
    public required string PackageName { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }

    public PackagesRequestUpdatePackage? Body { get; init; }
}
