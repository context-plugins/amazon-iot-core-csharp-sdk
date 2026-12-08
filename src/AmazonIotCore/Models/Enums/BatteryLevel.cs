using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Sidewalk device battery level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BatteryLevel>))]
public sealed class BatteryLevel : OpenStringEnum<BatteryLevel>
{
    private BatteryLevel(string value) : base(value)
    {
    }

    public static readonly BatteryLevel Normal = new("normal");

    public static readonly BatteryLevel Low = new("low");

    public static readonly BatteryLevel Critical = new("critical");

    public TResult Match<TResult>(Func<TResult> onNormal,
        Func<TResult> onLow,
        Func<TResult> onCritical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Normal => onNormal(),
            _ when this == Low => onLow(),
            _ when this == Critical => onCritical(),
            _ => otherwise(Value)
        };

    public void Match(Action onNormal, Action onLow, Action onCritical, Action<string> otherwise)
    {
        if (this == Normal) onNormal();
        else if (this == Low) onLow();
        else if (this == Critical) onCritical();
        else otherwise(Value);
    }
}
