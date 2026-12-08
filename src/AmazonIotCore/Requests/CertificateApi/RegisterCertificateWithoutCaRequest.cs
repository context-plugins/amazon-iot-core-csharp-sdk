using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.CertificateApi;

/// <summary>
/// The inputs of the RegisterCertificateWithoutCa operation.
/// </summary>
public sealed record RegisterCertificateWithoutCaRequest
{
    public CertificateRegisterNoCaRequest? Body { get; init; }
}
