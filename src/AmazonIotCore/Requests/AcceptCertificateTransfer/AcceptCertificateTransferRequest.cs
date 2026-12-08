namespace AmazonIotCore.Requests.AcceptCertificateTransfer;

/// <summary>
/// The inputs of the AcceptCertificateTransferInvoke operation.
/// </summary>
public sealed record AcceptCertificateTransferRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }

    /// <summary>
    /// Specifies whether the certificate is active.
    /// </summary>
    public bool? SetAsActive { get; init; }
}
