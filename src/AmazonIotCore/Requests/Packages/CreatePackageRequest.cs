using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Packages;

/// <summary>
/// The inputs of the CreatePackage operation.
/// </summary>
public sealed record CreatePackageRequest
{
    /// <summary>
    /// The name of the new software package.
    /// </summary>
    public required string PackageName { get; init; }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }

    public PackagesRequest? Body { get; init; }
}
