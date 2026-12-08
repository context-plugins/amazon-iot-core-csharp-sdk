using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Denotes whether the Amazon ID event topic is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AmazonIdEventTopic>))]
public sealed class AmazonIdEventTopic : OpenStringEnum<AmazonIdEventTopic>
{
    private AmazonIdEventTopic(string value) : base(value)
    {
    }

    public static readonly AmazonIdEventTopic Enabled = new("Enabled");

    public static readonly AmazonIdEventTopic Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
