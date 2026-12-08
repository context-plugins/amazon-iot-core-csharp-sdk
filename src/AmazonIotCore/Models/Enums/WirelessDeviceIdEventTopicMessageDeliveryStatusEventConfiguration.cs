using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Denotes whether the wireless device ID message delivery status event topic is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WirelessDeviceIdEventTopicMessageDeliveryStatusEventConfiguration>))]
public sealed class WirelessDeviceIdEventTopicMessageDeliveryStatusEventConfiguration : OpenStringEnum<WirelessDeviceIdEventTopicMessageDeliveryStatusEventConfiguration>
{
    private WirelessDeviceIdEventTopicMessageDeliveryStatusEventConfiguration(string value) : base(value)
    {
    }

    public static readonly WirelessDeviceIdEventTopicMessageDeliveryStatusEventConfiguration Enabled = new("Enabled");

    public static readonly WirelessDeviceIdEventTopicMessageDeliveryStatusEventConfiguration Disabled = new("Disabled");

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
