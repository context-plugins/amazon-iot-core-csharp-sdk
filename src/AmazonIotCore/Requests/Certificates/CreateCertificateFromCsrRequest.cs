using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the CreateCertificateFromCsr operation.
/// </summary>
public sealed record CreateCertificateFromCsrRequest
{
    /// <summary>
    /// Specifies whether the certificate is active.
    /// </summary>
    public bool? SetAsActive { get; init; }

    public CertificatesRequest? Body { get; init; }
}
