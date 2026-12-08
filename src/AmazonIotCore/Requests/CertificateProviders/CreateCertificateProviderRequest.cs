using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.CertificateProviders;

/// <summary>
/// The inputs of the CreateCertificateProvider operation.
/// </summary>
public sealed record CreateCertificateProviderRequest
{
    /// <summary>
    /// The name of the certificate provider.
    /// </summary>
    public required string CertificateProviderName { get; init; }

    public CertificateProvidersRequest? Body { get; init; }
}
