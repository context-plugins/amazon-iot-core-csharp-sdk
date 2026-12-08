using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The range key type. Valid values are "STRING" or "NUMBER"
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RangeKeyType>))]
public sealed class RangeKeyType : OpenStringEnum<RangeKeyType>
{
    private RangeKeyType(string value) : base(value)
    {
    }

    public static readonly RangeKeyType String = new("STRING");

    public static readonly RangeKeyType Number = new("NUMBER");

    public TResult Match<TResult>(Func<TResult> onString, Func<TResult> onNumber, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onNumber, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else otherwise(Value);
    }
}
