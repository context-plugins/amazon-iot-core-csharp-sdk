using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePackageConfiguration operation.
/// </summary>
public sealed record UpdatePackageConfigurationRequest
{
    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    public string? ClientToken { get; init; }

    public GetPackageConfigurationResponse? Body { get; init; }
}
