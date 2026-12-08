using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Cacertificates;

/// <summary>
/// The inputs of the RegisterCaCertificate2 operation.
/// </summary>
public sealed record RegisterCaCertificate2Request
{
    /// <summary>
    /// A boolean value that specifies if the CA certificate is set to active. Valid values: ACTIVE | INACTIVE
    /// </summary>
    public bool? SetAsActive { get; init; }

    /// <summary>
    /// Allows this CA certificate to be used for auto registration of device certificates.
    /// </summary>
    public bool? AllowAutoRegistration { get; init; }

    public CacertificateRequestRegisterCaCertificate? Body { get; init; }
}
