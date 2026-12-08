using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the RegisterCertificateWithoutCa2 operation.
/// </summary>
public sealed record RegisterCertificateWithoutCa2Request
{
    public CertificateRegisterNoCaRequest? Body { get; init; }
}
