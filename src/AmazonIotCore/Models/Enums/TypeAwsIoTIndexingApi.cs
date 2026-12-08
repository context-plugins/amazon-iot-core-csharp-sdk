using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The data type of the field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsIoTIndexingApi>))]
public sealed class TypeAwsIoTIndexingApi : OpenStringEnum<TypeAwsIoTIndexingApi>
{
    private TypeAwsIoTIndexingApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsIoTIndexingApi Number = new("Number");

    public static readonly TypeAwsIoTIndexingApi String = new("String");

    public static readonly TypeAwsIoTIndexingApi Boolean = new("Boolean");

    public TResult Match<TResult>(Func<TResult> onNumber,
        Func<TResult> onString,
        Func<TResult> onBoolean,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Number => onNumber(),
            _ when this == String => onString(),
            _ when this == Boolean => onBoolean(),
            _ => otherwise(Value)
        };

    public void Match(Action onNumber, Action onString, Action onBoolean, Action<string> otherwise)
    {
        if (this == Number) onNumber();
        else if (this == String) onString();
        else if (this == Boolean) onBoolean();
        else otherwise(Value);
    }
}
