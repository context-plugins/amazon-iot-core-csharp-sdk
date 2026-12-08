using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The major version of the InfluxDB instance. Valid values are V2 and V3.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InfluxDbVersion>))]
public sealed class InfluxDbVersion : OpenStringEnum<InfluxDbVersion>
{
    private InfluxDbVersion(string value) : base(value)
    {
    }

    public static readonly InfluxDbVersion V2 = new("V2");

    public static readonly InfluxDbVersion V3 = new("V3");

    public TResult Match<TResult>(Func<TResult> onV2, Func<TResult> onV3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V2 => onV2(),
            _ when this == V3 => onV3(),
            _ => otherwise(Value)
        };

    public void Match(Action onV2, Action onV3, Action<string> otherwise)
    {
        if (this == V2) onV2();
        else if (this == V3) onV3();
        else otherwise(Value);
    }
}
