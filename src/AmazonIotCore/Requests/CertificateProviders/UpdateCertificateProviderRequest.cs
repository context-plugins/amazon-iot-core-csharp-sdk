using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.CertificateProviders;

/// <summary>
/// The inputs of the UpdateCertificateProvider operation.
/// </summary>
public sealed record UpdateCertificateProviderRequest
{
    /// <summary>
    /// The name of the certificate provider.
    /// </summary>
    public required string CertificateProviderName { get; init; }

    public CertificateProvidersRequestUpdateCertificateProvider? Body { get; init; }
}
