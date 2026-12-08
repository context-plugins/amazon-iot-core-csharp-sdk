using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The Sidewalk device status, such as provisioned or registered.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTWirelessDevicesApi>))]
public sealed class StatusAwsIoTWirelessDevicesApi : OpenStringEnum<StatusAwsIoTWirelessDevicesApi>
{
    private StatusAwsIoTWirelessDevicesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTWirelessDevicesApi Provisioned = new("PROVISIONED");

    public static readonly StatusAwsIoTWirelessDevicesApi Registered = new("REGISTERED");

    public static readonly StatusAwsIoTWirelessDevicesApi Activated = new("ACTIVATED");

    public static readonly StatusAwsIoTWirelessDevicesApi Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onProvisioned,
        Func<TResult> onRegistered,
        Func<TResult> onActivated,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioned => onProvisioned(),
            _ when this == Registered => onRegistered(),
            _ when this == Activated => onActivated(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioned,
        Action onRegistered,
        Action onActivated,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Provisioned) onProvisioned();
        else if (this == Registered) onRegistered();
        else if (this == Activated) onActivated();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
