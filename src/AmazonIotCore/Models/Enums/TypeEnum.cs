using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of the command parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum String = new("STRING");

    public static readonly TypeEnum Integer = new("INTEGER");

    public static readonly TypeEnum Double = new("DOUBLE");

    public static readonly TypeEnum Long = new("LONG");

    public static readonly TypeEnum Unsignedlong = new("UNSIGNEDLONG");

    public static readonly TypeEnum Boolean = new("BOOLEAN");

    public static readonly TypeEnum Binary = new("BINARY");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onInteger,
        Func<TResult> onDouble,
        Func<TResult> onLong,
        Func<TResult> onUnsignedlong,
        Func<TResult> onBoolean,
        Func<TResult> onBinary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Integer => onInteger(),
            _ when this == Double => onDouble(),
            _ when this == Long => onLong(),
            _ when this == Unsignedlong => onUnsignedlong(),
            _ when this == Boolean => onBoolean(),
            _ when this == Binary => onBinary(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onInteger,
        Action onDouble,
        Action onLong,
        Action onUnsignedlong,
        Action onBoolean,
        Action onBinary,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Integer) onInteger();
        else if (this == Double) onDouble();
        else if (this == Long) onLong();
        else if (this == Unsignedlong) onUnsignedlong();
        else if (this == Boolean) onBoolean();
        else if (this == Binary) onBinary();
        else otherwise(Value);
    }
}
