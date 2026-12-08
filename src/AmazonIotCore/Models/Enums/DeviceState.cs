using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Device state defines the device status of sidewalk device.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceState>))]
public sealed class DeviceState : OpenStringEnum<DeviceState>
{
    private DeviceState(string value) : base(value)
    {
    }

    public static readonly DeviceState Provisioned = new("Provisioned");

    public static readonly DeviceState RegisteredNotSeen = new("RegisteredNotSeen");

    public static readonly DeviceState RegisteredReachable = new("RegisteredReachable");

    public static readonly DeviceState RegisteredUnreachable = new("RegisteredUnreachable");

    public TResult Match<TResult>(Func<TResult> onProvisioned,
        Func<TResult> onRegisteredNotSeen,
        Func<TResult> onRegisteredReachable,
        Func<TResult> onRegisteredUnreachable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioned => onProvisioned(),
            _ when this == RegisteredNotSeen => onRegisteredNotSeen(),
            _ when this == RegisteredReachable => onRegisteredReachable(),
            _ when this == RegisteredUnreachable => onRegisteredUnreachable(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioned,
        Action onRegisteredNotSeen,
        Action onRegisteredReachable,
        Action onRegisteredUnreachable,
        Action<string> otherwise)
    {
        if (this == Provisioned) onProvisioned();
        else if (this == RegisteredNotSeen) onRegisteredNotSeen();
        else if (this == RegisteredReachable) onRegisteredReachable();
        else if (this == RegisteredUnreachable) onRegisteredUnreachable();
        else otherwise(Value);
    }
}
