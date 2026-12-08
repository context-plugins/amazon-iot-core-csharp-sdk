using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.RejectCertificateTransfer;

/// <summary>
/// The inputs of the RejectCertificateTransferInvoke operation.
/// </summary>
public sealed record RejectCertificateTransferOperationRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }

    public RejectCertificateTransferRequest? Body { get; init; }
}
