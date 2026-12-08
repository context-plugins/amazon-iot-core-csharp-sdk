using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the UpdateCertificate operation.
/// </summary>
public sealed record UpdateCertificateRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }

    /// <summary>
    /// The new status. Note: Setting the status to PENDING_TRANSFER or PENDING_ACTIVATION will result in an exception being thrown. PENDING_TRANSFER and PENDING_ACTIVATION are statuses used internally by IoT. They are not intended for developer use. Note: The status value REGISTER_INACTIVE is deprecated and should not be used.
    /// </summary>
    public required NewStatusAwsIoTCertificatesApi NewStatus { get; init; }
}
