namespace AmazonIotCore.Requests.CertificateProviders;

/// <summary>
/// The inputs of the DescribeCertificateProvider operation.
/// </summary>
public sealed record DescribeCertificateProviderRequest
{
    /// <summary>
    /// The name of the certificate provider.
    /// </summary>
    public required string CertificateProviderName { get; init; }
}
