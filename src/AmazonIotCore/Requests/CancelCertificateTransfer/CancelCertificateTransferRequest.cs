namespace AmazonIotCore.Requests.CancelCertificateTransfer;

/// <summary>
/// The inputs of the CancelCertificateTransferInvoke operation.
/// </summary>
public sealed record CancelCertificateTransferRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }
}
