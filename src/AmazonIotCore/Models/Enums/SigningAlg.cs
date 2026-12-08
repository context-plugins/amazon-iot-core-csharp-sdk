using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The certificate chain algorithm provided by sidewalk.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SigningAlg>))]
public sealed class SigningAlg : OpenStringEnum<SigningAlg>
{
    private SigningAlg(string value) : base(value)
    {
    }

    public static readonly SigningAlg Ed25519 = new("Ed25519");

    public static readonly SigningAlg P256R1 = new("P256r1");

    public TResult Match<TResult>(Func<TResult> onEd25519, Func<TResult> onP256R1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ed25519 => onEd25519(),
            _ when this == P256R1 => onP256R1(),
            _ => otherwise(Value)
        };

    public void Match(Action onEd25519, Action onP256R1, Action<string> otherwise)
    {
        if (this == Ed25519) onEd25519();
        else if (this == P256R1) onP256R1();
        else otherwise(Value);
    }
}
