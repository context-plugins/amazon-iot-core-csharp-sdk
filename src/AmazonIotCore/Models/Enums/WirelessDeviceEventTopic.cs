using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Denotes whether the wireless device join event topic is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WirelessDeviceEventTopic>))]
public sealed class WirelessDeviceEventTopic : OpenStringEnum<WirelessDeviceEventTopic>
{
    private WirelessDeviceEventTopic(string value) : base(value)
    {
    }

    public static readonly WirelessDeviceEventTopic Enabled = new("Enabled");

    public static readonly WirelessDeviceEventTopic Disabled = new("Disabled");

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
