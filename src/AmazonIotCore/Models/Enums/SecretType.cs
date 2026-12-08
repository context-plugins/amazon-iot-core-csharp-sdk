using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of the secret that contains the InfluxDB API token. Valid values are SecretString and SecretBinary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecretType>))]
public sealed class SecretType : OpenStringEnum<SecretType>
{
    private SecretType(string value) : base(value)
    {
    }

    public static readonly SecretType SecretString = new("SecretString");

    public static readonly SecretType SecretBinary = new("SecretBinary");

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
