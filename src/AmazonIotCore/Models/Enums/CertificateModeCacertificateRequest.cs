using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Describes the certificate mode in which the Certificate Authority (CA) will be registered. If the verificationCertificate field is not provided, set certificateMode to be SNI_ONLY. If the verificationCertificate field is provided, set certificateMode to be DEFAULT. When certificateMode is not provided, it defaults to DEFAULT. All the device certificates that are registered using this CA will be registered in the same certificate mode as the CA. For more information about certificate mode for device certificates, see certificate mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CertificateModeCacertificateRequest>))]
public sealed class CertificateModeCacertificateRequest : OpenStringEnum<CertificateModeCacertificateRequest>
{
    private CertificateModeCacertificateRequest(string value) : base(value)
    {
    }

    public static readonly CertificateModeCacertificateRequest Default = new("DEFAULT");

    public static readonly CertificateModeCacertificateRequest SniOnly = new("SNI_ONLY");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onSniOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == SniOnly => onSniOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onSniOnly, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == SniOnly) onSniOnly();
        else otherwise(Value);
    }
}
