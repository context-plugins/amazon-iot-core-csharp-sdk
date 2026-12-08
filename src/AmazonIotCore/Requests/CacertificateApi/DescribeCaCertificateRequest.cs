namespace AmazonIotCore.Requests.CacertificateApi;

/// <summary>
/// The inputs of the DescribeCaCertificate operation.
/// </summary>
public sealed record DescribeCaCertificateRequest
{
    /// <summary>
    /// The CA certificate identifier.
    /// </summary>
    public required string CertificateId { get; init; }
}
