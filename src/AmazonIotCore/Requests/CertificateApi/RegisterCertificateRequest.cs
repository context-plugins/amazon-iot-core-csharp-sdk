using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.CertificateApi;

/// <summary>
/// The inputs of the RegisterCertificate operation.
/// </summary>
public sealed record RegisterCertificateRequest
{
    /// <summary>
    /// A boolean value that specifies if the certificate is set to active. Valid values: ACTIVE | INACTIVE
    /// </summary>
    public bool? SetAsActive { get; init; }

    public CertificateRegisterRequest? Body { get; init; }
}
