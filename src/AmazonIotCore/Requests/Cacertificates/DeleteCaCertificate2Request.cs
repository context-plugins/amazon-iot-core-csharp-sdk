namespace AmazonIotCore.Requests.Cacertificates;

/// <summary>
/// The inputs of the DeleteCaCertificate2 operation.
/// </summary>
public sealed record DeleteCaCertificate2Request
{
    /// <summary>
    /// The ID of the certificate to delete. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }
}
