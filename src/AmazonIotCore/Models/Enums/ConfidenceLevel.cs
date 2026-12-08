using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The sensitivity of anomalous behavior evaluation. Can be Low, Medium, or High.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfidenceLevel>))]
public sealed class ConfidenceLevel : OpenStringEnum<ConfidenceLevel>
{
    private ConfidenceLevel(string value) : base(value)
    {
    }

    public static readonly ConfidenceLevel Low = new("LOW");

    public static readonly ConfidenceLevel Medium = new("MEDIUM");

    public static readonly ConfidenceLevel High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
