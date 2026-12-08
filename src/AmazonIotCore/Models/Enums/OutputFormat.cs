using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Converts the command preprocessor result to the format defined by this parameter, before sending it to the device.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputFormat>))]
public sealed class OutputFormat : OpenStringEnum<OutputFormat>
{
    private OutputFormat(string value) : base(value)
    {
    }

    public static readonly OutputFormat Json = new("JSON");

    public static readonly OutputFormat Cbor = new("CBOR");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onCbor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Cbor => onCbor(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onCbor, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Cbor) onCbor();
        else otherwise(Value);
    }
}
