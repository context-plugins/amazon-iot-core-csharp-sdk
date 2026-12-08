using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// An enumerated string that speciﬁes the authentication type. CUSTOM_AUTH_X509 - Use custom authentication and authorization with additional details from the X.509 client certificate. CUSTOM_AUTH - Use custom authentication and authorization. For more information, see Custom authentication and authorization. AWS_X509 - Use X.509 client certificates without custom authentication and authorization. For more information, see X.509 client certificates. AWS_SIGV4 - Use Amazon Web Services Signature Version 4. For more information, see IAM users, groups, and roles. DEFAULT - Use a combination of port
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationType>))]
public sealed class AuthenticationType : OpenStringEnum<AuthenticationType>
{
    private AuthenticationType(string value) : base(value)
    {
    }

    public static readonly AuthenticationType CustomAuthX509 = new("CUSTOM_AUTH_X509");

    public static readonly AuthenticationType CustomAuth = new("CUSTOM_AUTH");

    public static readonly AuthenticationType AwsX509 = new("AWS_X509");

    public static readonly AuthenticationType AwsSigv4 = new("AWS_SIGV4");

    public static readonly AuthenticationType Default = new("DEFAULT");

    public TResult Match<TResult>(Func<TResult> onCustomAuthX509,
        Func<TResult> onCustomAuth,
        Func<TResult> onAwsX509,
        Func<TResult> onAwsSigv4,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomAuthX509 => onCustomAuthX509(),
            _ when this == CustomAuth => onCustomAuth(),
            _ when this == AwsX509 => onAwsX509(),
            _ when this == AwsSigv4 => onAwsSigv4(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomAuthX509,
        Action onCustomAuth,
        Action onAwsX509,
        Action onAwsSigv4,
        Action onDefault,
        Action<string> otherwise)
    {
        if (this == CustomAuthX509) onCustomAuthX509();
        else if (this == CustomAuth) onCustomAuth();
        else if (this == AwsX509) onAwsX509();
        else if (this == AwsSigv4) onAwsSigv4();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
