using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WirelessDeviceFrameInfo>))]
public sealed class WirelessDeviceFrameInfo : OpenStringEnum<WirelessDeviceFrameInfo>
{
    private WirelessDeviceFrameInfo(string value) : base(value)
    {
    }

    public static readonly WirelessDeviceFrameInfo Enabled = new("ENABLED");

    public static readonly WirelessDeviceFrameInfo Disabled = new("DISABLED");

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
