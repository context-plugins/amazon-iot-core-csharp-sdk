using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The precision of the timestamp written with each data point. Valid values are s (seconds), ms (milliseconds), us (microseconds), and ns (nanoseconds). If omitted, the topic rule action uses ms.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimestampUnit>))]
public sealed class TimestampUnit : OpenStringEnum<TimestampUnit>
{
    private TimestampUnit(string value) : base(value)
    {
    }

    public static readonly TimestampUnit S = new("s");

    public static readonly TimestampUnit Ms = new("ms");

    public static readonly TimestampUnit Us = new("us");

    public static readonly TimestampUnit Ns = new("ns");

    public TResult Match<TResult>(Func<TResult> onS,
        Func<TResult> onMs,
        Func<TResult> onUs,
        Func<TResult> onNs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S => onS(),
            _ when this == Ms => onMs(),
            _ when this == Us => onUs(),
            _ when this == Ns => onNs(),
            _ => otherwise(Value)
        };

    public void Match(Action onS, Action onMs, Action onUs, Action onNs, Action<string> otherwise)
    {
        if (this == S) onS();
        else if (this == Ms) onMs();
        else if (this == Us) onUs();
        else if (this == Ns) onNs();
        else otherwise(Value);
    }
}
