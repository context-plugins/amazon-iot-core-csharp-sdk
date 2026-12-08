namespace AmazonIotCore.Requests.Cacertificates;

/// <summary>
/// The inputs of the DescribeCaCertificate2 operation.
/// </summary>
public sealed record DescribeCaCertificate2Request
{
    /// <summary>
    /// The CA certificate identifier.
    /// </summary>
    public required string CertificateId { get; init; }
}
