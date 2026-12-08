using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of the secret that contains the InfluxDB API token. Valid values are SecretString and SecretBinary. If omitted, IoT reads the secret as a string.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecretTypeInfluxDbDestinationConfiguration>))]
public sealed class SecretTypeInfluxDbDestinationConfiguration : OpenStringEnum<SecretTypeInfluxDbDestinationConfiguration>
{
    private SecretTypeInfluxDbDestinationConfiguration(string value) : base(value)
    {
    }

    public static readonly SecretTypeInfluxDbDestinationConfiguration SecretString = new("SecretString");

    public static readonly SecretTypeInfluxDbDestinationConfiguration SecretBinary = new("SecretBinary");

    public TResult Match<TResult>(Func<TResult> onSecretString,
        Func<TResult> onSecretBinary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SecretString => onSecretString(),
            _ when this == SecretBinary => onSecretBinary(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecretString, Action onSecretBinary, Action<string> otherwise)
    {
        if (this == SecretString) onSecretString();
        else if (this == SecretBinary) onSecretBinary();
        else otherwise(Value);
    }
}
