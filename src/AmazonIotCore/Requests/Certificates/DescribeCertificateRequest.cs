namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the DescribeCertificate operation.
/// </summary>
public sealed record DescribeCertificateRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }
}
