using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VerificationStateListViolationEvents>))]
public sealed class VerificationStateListViolationEvents : OpenStringEnum<VerificationStateListViolationEvents>
{
    private VerificationStateListViolationEvents(string value) : base(value)
    {
    }

    public static readonly VerificationStateListViolationEvents FalsePositive = new("FALSE_POSITIVE");

    public static readonly VerificationStateListViolationEvents BenignPositive = new("BENIGN_POSITIVE");

    public static readonly VerificationStateListViolationEvents TruePositive = new("TRUE_POSITIVE");

    public static readonly VerificationStateListViolationEvents Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onFalsePositive,
        Func<TResult> onBenignPositive,
        Func<TResult> onTruePositive,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FalsePositive => onFalsePositive(),
            _ when this == BenignPositive => onBenignPositive(),
            _ when this == TruePositive => onTruePositive(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onFalsePositive,
        Action onBenignPositive,
        Action onTruePositive,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == FalsePositive) onFalsePositive();
        else if (this == BenignPositive) onBenignPositive();
        else if (this == TruePositive) onTruePositive();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
