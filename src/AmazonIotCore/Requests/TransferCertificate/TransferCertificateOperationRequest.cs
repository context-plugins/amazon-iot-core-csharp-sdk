using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.TransferCertificate;

/// <summary>
/// The inputs of the TransferCertificateInvoke operation.
/// </summary>
public sealed record TransferCertificateOperationRequest
{
    /// <summary>
    /// The ID of the certificate. (The last part of the certificate ARN contains the certificate ID.)
    /// </summary>
    public required string CertificateId { get; init; }

    /// <summary>
    /// The Amazon Web Services account.
    /// </summary>
    public required string TargetAwsAccount { get; init; }

    public TransferCertificateRequest? Body { get; init; }
}
