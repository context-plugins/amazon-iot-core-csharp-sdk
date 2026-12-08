namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the DeleteCertificate operation.
/// </summary>
public sealed record DeleteCertificateRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }

    /// <summary>
    /// Forces the deletion of a certificate if it is inactive and is not attached to an IoT thing.
    /// </summary>
    public bool? ForceDelete { get; init; }
}
