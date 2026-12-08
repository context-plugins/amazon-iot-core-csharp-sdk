using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventWirelessDeviceEventLogOption>))]
public sealed class EventWirelessDeviceEventLogOption : OpenStringEnum<EventWirelessDeviceEventLogOption>
{
    private EventWirelessDeviceEventLogOption(string value) : base(value)
    {
    }

    public static readonly EventWirelessDeviceEventLogOption Join = new("Join");

    public static readonly EventWirelessDeviceEventLogOption Rejoin = new("Rejoin");

    public static readonly EventWirelessDeviceEventLogOption UplinkData = new("Uplink_Data");

    public static readonly EventWirelessDeviceEventLogOption DownlinkData = new("Downlink_Data");

    public static readonly EventWirelessDeviceEventLogOption Registration = new("Registration");

    public TResult Match<TResult>(Func<TResult> onJoin,
        Func<TResult> onRejoin,
        Func<TResult> onUplinkData,
        Func<TResult> onDownlinkData,
        Func<TResult> onRegistration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Join => onJoin(),
            _ when this == Rejoin => onRejoin(),
            _ when this == UplinkData => onUplinkData(),
            _ when this == DownlinkData => onDownlinkData(),
            _ when this == Registration => onRegistration(),
            _ => otherwise(Value)
        };

    public void Match(Action onJoin,
        Action onRejoin,
        Action onUplinkData,
        Action onDownlinkData,
        Action onRegistration,
        Action<string> otherwise)
    {
        if (this == Join) onJoin();
        else if (this == Rejoin) onRejoin();
        else if (this == UplinkData) onUplinkData();
        else if (this == DownlinkData) onDownlinkData();
        else if (this == Registration) onRegistration();
        else otherwise(Value);
    }
}
