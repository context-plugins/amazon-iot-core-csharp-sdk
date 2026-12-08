namespace AmazonIotCore.Requests.CacertificateApi;

/// <summary>
/// The inputs of the DeleteCaCertificate operation.
/// </summary>
public sealed record DeleteCaCertificateRequest
{
    /// <summary>
    /// The ID of the certificate to delete. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }
}
