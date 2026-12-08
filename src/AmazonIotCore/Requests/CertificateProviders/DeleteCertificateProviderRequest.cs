namespace AmazonIotCore.Requests.CertificateProviders;

/// <summary>
/// The inputs of the DeleteCertificateProvider operation.
/// </summary>
public sealed record DeleteCertificateProviderRequest
{
    /// <summary>
    /// The name of the certificate provider.
    /// </summary>
    public required string CertificateProviderName { get; init; }
}
