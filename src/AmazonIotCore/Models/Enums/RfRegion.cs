using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RfRegion>))]
public sealed class RfRegion : OpenStringEnum<RfRegion>
{
    private RfRegion(string value) : base(value)
    {
    }

    public static readonly RfRegion Eu868 = new("EU868");

    public static readonly RfRegion Us915 = new("US915");

    public static readonly RfRegion Au915 = new("AU915");

    public static readonly RfRegion As9231 = new("AS923-1");

    public static readonly RfRegion As9232 = new("AS923-2");

    public static readonly RfRegion As9233 = new("AS923-3");

    public static readonly RfRegion As9234 = new("AS923-4");

    public static readonly RfRegion Eu433 = new("EU433");

    public static readonly RfRegion Cn470 = new("CN470");

    public static readonly RfRegion Cn779 = new("CN779");

    public static readonly RfRegion Ru864 = new("RU864");

    public static readonly RfRegion Kr920 = new("KR920");

    public static readonly RfRegion In865 = new("IN865");

    public TResult Match<TResult>(Func<TResult> onEu868,
        Func<TResult> onUs915,
        Func<TResult> onAu915,
        Func<TResult> onAs9231,
        Func<TResult> onAs9232,
        Func<TResult> onAs9233,
        Func<TResult> onAs9234,
        Func<TResult> onEu433,
        Func<TResult> onCn470,
        Func<TResult> onCn779,
        Func<TResult> onRu864,
        Func<TResult> onKr920,
        Func<TResult> onIn865,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eu868 => onEu868(),
            _ when this == Us915 => onUs915(),
            _ when this == Au915 => onAu915(),
            _ when this == As9231 => onAs9231(),
            _ when this == As9232 => onAs9232(),
            _ when this == As9233 => onAs9233(),
            _ when this == As9234 => onAs9234(),
            _ when this == Eu433 => onEu433(),
            _ when this == Cn470 => onCn470(),
            _ when this == Cn779 => onCn779(),
            _ when this == Ru864 => onRu864(),
            _ when this == Kr920 => onKr920(),
            _ when this == In865 => onIn865(),
            _ => otherwise(Value)
        };

    public void Match(Action onEu868,
        Action onUs915,
        Action onAu915,
        Action onAs9231,
        Action onAs9232,
        Action onAs9233,
        Action onAs9234,
        Action onEu433,
        Action onCn470,
        Action onCn779,
        Action onRu864,
        Action onKr920,
        Action onIn865,
        Action<string> otherwise)
    {
        if (this == Eu868) onEu868();
        else if (this == Us915) onUs915();
        else if (this == Au915) onAu915();
        else if (this == As9231) onAs9231();
        else if (this == As9232) onAs9232();
        else if (this == As9233) onAs9233();
        else if (this == As9234) onAs9234();
        else if (this == Eu433) onEu433();
        else if (this == Cn470) onCn470();
        else if (this == Cn779) onCn779();
        else if (this == Ru864) onRu864();
        else if (this == Kr920) onKr920();
        else if (this == In865) onIn865();
        else otherwise(Value);
    }
}
