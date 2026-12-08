using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The integration status of the Device Location feature for LoRaWAN and Amazon Sidewalk enabled devices.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PositioningWirelessDeviceStatistics>))]
public sealed class PositioningWirelessDeviceStatistics : OpenStringEnum<PositioningWirelessDeviceStatistics>
{
    private PositioningWirelessDeviceStatistics(string value) : base(value)
    {
    }

    public static readonly PositioningWirelessDeviceStatistics Enabled = new("Enabled");

    public static readonly PositioningWirelessDeviceStatistics Disabled = new("Disabled");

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
