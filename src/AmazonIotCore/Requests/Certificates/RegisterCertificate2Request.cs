using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the RegisterCertificate2 operation.
/// </summary>
public sealed record RegisterCertificate2Request
{
    /// <summary>
    /// A boolean value that specifies if the certificate is set to active. Valid values: ACTIVE | INACTIVE
    /// </summary>
    public bool? SetAsActive { get; init; }

    public CertificateRegisterRequestAwsIoTCertificatesApi? Body { get; init; }
}
